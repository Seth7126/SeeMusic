using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020000B9 RID: 185
	[Serializable]
	public class Uri : Object
	{
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0002722C File Offset: 0x0002542C
		public unsafe bool IsImplicitFile
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsImplicitFile_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0002727C File Offset: 0x0002547C
		public unsafe bool IsUncOrDosPath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsUncOrDosPath_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x000272CC File Offset: 0x000254CC
		public unsafe bool IsDosPath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsDosPath_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0002731C File Offset: 0x0002551C
		public unsafe bool IsUncPath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsUncPath_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x0002736C File Offset: 0x0002556C
		public unsafe Uri.Flags HostType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_HostType_Private_get_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x000273BC File Offset: 0x000255BC
		public unsafe UriParser Syntax
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_Syntax_Private_get_UriParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr3) : null;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00027414 File Offset: 0x00025614
		public unsafe bool IsNotAbsoluteUri
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsNotAbsoluteUri_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00027464 File Offset: 0x00025664
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567804, RefRangeEnd = 567805, XrefRangeStart = 567799, XrefRangeEnd = 567804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IriParsingStatic(UriParser syntax)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(syntax);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IriParsingStatic_Internal_Static_Boolean_UriParser_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x000274BC File Offset: 0x000256BC
		public unsafe bool AllowIdn
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 567810, RefRangeEnd = 567818, XrefRangeStart = 567805, XrefRangeEnd = 567810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_AllowIdn_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0002750C File Offset: 0x0002570C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 567823, RefRangeEnd = 567827, XrefRangeStart = 567818, XrefRangeEnd = 567823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AllowIdnStatic(UriParser syntax, Uri.Flags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_AllowIdnStatic_Private_Boolean_UriParser_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00027588 File Offset: 0x00025788
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsIntranet(string schemeHost)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(schemeHost);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsIntranet_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x000275F0 File Offset: 0x000257F0
		public unsafe bool UserDrivenParsing
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 567827, RefRangeEnd = 567829, XrefRangeStart = 567827, XrefRangeEnd = 567827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_UserDrivenParsing_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00027640 File Offset: 0x00025840
		[CallerCount(0)]
		public unsafe void SetUserDrivenParsing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_SetUserDrivenParsing_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00027684 File Offset: 0x00025884
		public unsafe ushort SecuredPathIndex
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 567829, RefRangeEnd = 567833, XrefRangeStart = 567829, XrefRangeEnd = 567829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_SecuredPathIndex_Private_get_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x000276D4 File Offset: 0x000258D4
		[CallerCount(0)]
		public unsafe bool NotAny(Uri.Flags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_NotAny_Private_Boolean_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00027738 File Offset: 0x00025938
		[CallerCount(0)]
		public unsafe bool InFact(Uri.Flags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_InFact_Private_Boolean_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0002779C File Offset: 0x0002599C
		[CallerCount(0)]
		public unsafe static bool StaticNotAny(Uri.Flags allFlags, Uri.Flags checkFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_StaticNotAny_Private_Static_Boolean_Flags_Flags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00027804 File Offset: 0x00025A04
		[CallerCount(0)]
		public unsafe static bool StaticInFact(Uri.Flags allFlags, Uri.Flags checkFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_StaticInFact_Private_Static_Boolean_Flags_Flags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0002786C File Offset: 0x00025A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567833, XrefRangeEnd = 567834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri.UriInfo EnsureUriInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_EnsureUriInfo_Private_UriInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri.UriInfo>(intPtr3) : null;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000278C4 File Offset: 0x00025AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567834, XrefRangeEnd = 567835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureParseRemaining()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_EnsureParseRemaining_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00027908 File Offset: 0x00025B08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567835, XrefRangeEnd = 567837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureHostString(bool allowDnsOptimization)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allowDnsOptimization;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_EnsureHostString_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0002795C File Offset: 0x00025B5C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 567845, RefRangeEnd = 567857, XrefRangeStart = 567837, XrefRangeEnd = 567845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri(string uriString)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x000279C0 File Offset: 0x00025BC0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 567859, RefRangeEnd = 567867, XrefRangeStart = 567857, XrefRangeEnd = 567859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri(string uriString, UriKind uriKind)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr__ctor_Public_Void_String_UriKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00027A38 File Offset: 0x00025C38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 567869, RefRangeEnd = 567873, XrefRangeStart = 567867, XrefRangeEnd = 567869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri(Uri baseUri, string relativeUri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(relativeUri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr__ctor_Public_Void_Uri_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00027AB4 File Offset: 0x00025CB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567902, RefRangeEnd = 567903, XrefRangeStart = 567873, XrefRangeEnd = 567902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateUri(Uri baseUri, string relativeUri, bool dontEscape)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(relativeUri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dontEscape;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CreateUri_Private_Void_Uri_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00027B38 File Offset: 0x00025D38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567917, RefRangeEnd = 567919, XrefRangeStart = 567903, XrefRangeEnd = 567917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri(Uri baseUri, Uri relativeUri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(relativeUri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr__ctor_Public_Void_Uri_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00027BB4 File Offset: 0x00025DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567919, XrefRangeEnd = 567933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParsingError GetCombinedString(Uri baseUri, string relativeStr, bool dontEscape, ref string result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(relativeStr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dontEscape;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(result);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetCombinedString_Private_Static_ParsingError_Uri_String_Boolean_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			result = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00027C68 File Offset: 0x00025E68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567945, RefRangeEnd = 567947, XrefRangeStart = 567933, XrefRangeEnd = 567945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UriFormatException GetException(ParsingError err)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref err;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetException_Private_Static_UriFormatException_ParsingError_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UriFormatException>(intPtr3) : null;
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00027CC4 File Offset: 0x00025EC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567947, XrefRangeEnd = 567969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00027D44 File Offset: 0x00025F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567969, XrefRangeEnd = 567982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00027DBC File Offset: 0x00025FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetObjectData_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00027E34 File Offset: 0x00026034
		public unsafe string AbsolutePath
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 567985, RefRangeEnd = 567993, XrefRangeStart = 567982, XrefRangeEnd = 567985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_AbsolutePath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00027E80 File Offset: 0x00026080
		public unsafe string PrivateAbsolutePath
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 568001, RefRangeEnd = 568003, XrefRangeStart = 567993, XrefRangeEnd = 568001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_PrivateAbsolutePath_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00027ECC File Offset: 0x000260CC
		public unsafe string AbsoluteUri
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 568011, RefRangeEnd = 568016, XrefRangeStart = 568003, XrefRangeEnd = 568011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_AbsoluteUri_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x00027F18 File Offset: 0x00026118
		public unsafe string LocalPath
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 568025, RefRangeEnd = 568029, XrefRangeStart = 568016, XrefRangeEnd = 568025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_LocalPath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x00027F64 File Offset: 0x00026164
		public unsafe string Authority
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 568038, RefRangeEnd = 568041, XrefRangeStart = 568029, XrefRangeEnd = 568038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_Authority_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00027FB0 File Offset: 0x000261B0
		public unsafe UriHostNameType HostNameType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 568046, RefRangeEnd = 568049, XrefRangeStart = 568041, XrefRangeEnd = 568046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_HostNameType_Public_get_UriHostNameType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00028000 File Offset: 0x00026200
		public unsafe bool IsDefaultPort
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 568052, RefRangeEnd = 568056, XrefRangeStart = 568049, XrefRangeEnd = 568052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsDefaultPort_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00028050 File Offset: 0x00026250
		public unsafe bool IsFile
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 568060, RefRangeEnd = 568061, XrefRangeStart = 568056, XrefRangeEnd = 568060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsFile_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x000280A0 File Offset: 0x000262A0
		public unsafe bool IsLoopback
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 568063, RefRangeEnd = 568065, XrefRangeStart = 568061, XrefRangeEnd = 568063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsLoopback_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x000280F0 File Offset: 0x000262F0
		public unsafe string PathAndQuery
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 568068, RefRangeEnd = 568076, XrefRangeStart = 568065, XrefRangeEnd = 568068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_PathAndQuery_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002813C File Offset: 0x0002633C
		public unsafe Il2CppStringArray Segments
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 568096, RefRangeEnd = 568098, XrefRangeStart = 568076, XrefRangeEnd = 568096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_Segments_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00028194 File Offset: 0x00026394
		public unsafe bool IsUnc
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsUnc_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x000281E4 File Offset: 0x000263E4
		public unsafe string Host
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 568107, RefRangeEnd = 568130, XrefRangeStart = 568098, XrefRangeEnd = 568107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_Host_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00028230 File Offset: 0x00026430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568130, XrefRangeEnd = 568132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StaticIsFile(UriParser syntax)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(syntax);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_StaticIsFile_Private_Static_Boolean_UriParser_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00028288 File Offset: 0x00026488
		public unsafe static Object InitializeLock
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568132, XrefRangeEnd = 568147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_InitializeLock_Private_Static_get_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x000282D0 File Offset: 0x000264D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568187, RefRangeEnd = 568188, XrefRangeStart = 568147, XrefRangeEnd = 568187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeUriConfig()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_InitializeUriConfig_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00028304 File Offset: 0x00026504
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568217, RefRangeEnd = 568218, XrefRangeStart = 568188, XrefRangeEnd = 568217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetLocalPath()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetLocalPath_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00028350 File Offset: 0x00026550
		public unsafe int Port
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 568223, RefRangeEnd = 568232, XrefRangeStart = 568218, XrefRangeEnd = 568223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_Port_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x000283A0 File Offset: 0x000265A0
		public unsafe string Query
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 568240, RefRangeEnd = 568242, XrefRangeStart = 568232, XrefRangeEnd = 568240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_Query_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x000283EC File Offset: 0x000265EC
		public unsafe string Fragment
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 568250, RefRangeEnd = 568253, XrefRangeStart = 568242, XrefRangeEnd = 568250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_Fragment_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00028438 File Offset: 0x00026638
		public unsafe string Scheme
		{
			[CallerCount(33)]
			[CachedScanResults(RefRangeStart = 568253, RefRangeEnd = 568286, XrefRangeStart = 568253, XrefRangeEnd = 568253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_Scheme_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00028484 File Offset: 0x00026684
		public unsafe bool OriginalStringSwitched
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568286, XrefRangeEnd = 568287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_OriginalStringSwitched_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x000284D4 File Offset: 0x000266D4
		public unsafe string OriginalString
		{
			[CallerCount(25)]
			[CachedScanResults(RefRangeStart = 568288, RefRangeEnd = 568313, XrefRangeStart = 568287, XrefRangeEnd = 568288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_OriginalString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00028520 File Offset: 0x00026720
		public unsafe string DnsSafeHost
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568313, XrefRangeEnd = 568318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_DnsSafeHost_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0002856C File Offset: 0x0002676C
		public unsafe bool IsAbsoluteUri
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 568318, RefRangeEnd = 568328, XrefRangeStart = 568318, XrefRangeEnd = 568318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_IsAbsoluteUri_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x000285BC File Offset: 0x000267BC
		public unsafe bool UserEscaped
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_UserEscaped_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0002860C File Offset: 0x0002680C
		public unsafe string UserInfo
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 568337, RefRangeEnd = 568342, XrefRangeStart = 568328, XrefRangeEnd = 568337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_UserInfo_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00028658 File Offset: 0x00026858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568342, RefRangeEnd = 568343, XrefRangeStart = 568342, XrefRangeEnd = 568342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGenDelim(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsGenDelim_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x000286AC File Offset: 0x000268AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568357, RefRangeEnd = 568358, XrefRangeStart = 568343, XrefRangeEnd = 568357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckSchemeName(string schemeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(schemeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckSchemeName_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00028704 File Offset: 0x00026904
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 568358, RefRangeEnd = 568361, XrefRangeStart = 568358, XrefRangeEnd = 568358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsHexDigit(char character)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref character;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsHexDigit_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00028758 File Offset: 0x00026958
		[CallerCount(0)]
		public unsafe static int FromHex(char digit)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref digit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_FromHex_Public_Static_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x000287AC File Offset: 0x000269AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568361, XrefRangeEnd = 568372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Uri.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00028808 File Offset: 0x00026A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568372, XrefRangeEnd = 568378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Uri.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00028860 File Offset: 0x00026A60
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 568378, RefRangeEnd = 568418, XrefRangeStart = 568378, XrefRangeEnd = 568378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Uri uri1, Uri uri2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uri2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Uri_Uri_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x000288D0 File Offset: 0x00026AD0
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 568418, RefRangeEnd = 568449, XrefRangeStart = 568418, XrefRangeEnd = 568418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Uri uri1, Uri uri2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uri2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Uri_Uri_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00028940 File Offset: 0x00026B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568449, XrefRangeEnd = 568476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object comparand)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparand);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Uri.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x000289B4 File Offset: 0x00026BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568476, XrefRangeEnd = 568483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckForColonInFirstPathSegment(string uriString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckForColonInFirstPathSegment_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00028A0C File Offset: 0x00026C0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568489, RefRangeEnd = 568490, XrefRangeStart = 568483, XrefRangeEnd = 568489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InternalEscapeString(string rawString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rawString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_InternalEscapeString_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00028A60 File Offset: 0x00026C60
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 568495, RefRangeEnd = 568501, XrefRangeStart = 568490, XrefRangeEnd = 568495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParsingError ParseScheme(string uriString, ref Uri.Flags flags, ref UriParser syntax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &flags;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ParseScheme_Private_Static_ParsingError_String_byref_Flags_byref_UriParser_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			syntax = ((intPtr4 == 0) ? null : new UriParser(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00028B04 File Offset: 0x00026D04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568506, RefRangeEnd = 568507, XrefRangeStart = 568501, XrefRangeEnd = 568506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UriFormatException ParseMinimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ParseMinimal_Internal_UriFormatException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UriFormatException>(intPtr3) : null;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00028B5C File Offset: 0x00026D5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568531, RefRangeEnd = 568532, XrefRangeStart = 568507, XrefRangeEnd = 568531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParsingError PrivateParseMinimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_PrivateParseMinimal_Private_ParsingError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00028BAC File Offset: 0x00026DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568532, XrefRangeEnd = 568538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrivateParseMinimalIri(string newHost, ushort idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newHost);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_PrivateParseMinimalIri_Private_Void_String_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00028C18 File Offset: 0x00026E18
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 568574, RefRangeEnd = 568596, XrefRangeStart = 568538, XrefRangeEnd = 568574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateUriInfo(Uri.Flags cF)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cF;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CreateUriInfo_Private_Void_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00028C6C File Offset: 0x00026E6C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 568626, RefRangeEnd = 568635, XrefRangeStart = 568596, XrefRangeEnd = 568626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateHostString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CreateHostString_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00028CB0 File Offset: 0x00026EB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 568646, RefRangeEnd = 568648, XrefRangeStart = 568635, XrefRangeEnd = 568646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateHostStringHelper(string str, ushort idx, ushort end, ref Uri.Flags flags, ref string scopeId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &flags;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(scopeId);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CreateHostStringHelper_Private_Static_String_String_UInt16_UInt16_byref_Flags_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			scopeId = IL2CPP.Il2CppStringToManaged(intPtr);
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00028D70 File Offset: 0x00026F70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568664, RefRangeEnd = 568665, XrefRangeStart = 568648, XrefRangeEnd = 568664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetHostViaCustomSyntax()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetHostViaCustomSyntax_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00028DB4 File Offset: 0x00026FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568665, XrefRangeEnd = 568666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetParts(UriComponents uriParts, UriFormat formatAs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uriParts;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatAs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetParts_Internal_String_UriComponents_UriFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00028E24 File Offset: 0x00027024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568666, XrefRangeEnd = 568670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetEscapedParts(UriComponents uriParts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uriParts;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetEscapedParts_Private_String_UriComponents_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00028E84 File Offset: 0x00027084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 568670, XrefRangeEnd = 568674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetUnescapedParts(UriComponents uriParts, UriFormat formatAs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uriParts;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatAs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetUnescapedParts_Private_String_UriComponents_UriFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00028EF4 File Offset: 0x000270F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 568730, RefRangeEnd = 568733, XrefRangeStart = 568674, XrefRangeEnd = 568730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReCreateParts(UriComponents parts, ushort nonCanonical, UriFormat formatAs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref parts;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nonCanonical;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatAs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ReCreateParts_Private_String_UriComponents_UInt16_UriFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00028F78 File Offset: 0x00027178
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 568768, RefRangeEnd = 568771, XrefRangeStart = 568733, XrefRangeEnd = 568768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetUriPartsFromUserString(UriComponents uriParts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uriParts;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetUriPartsFromUserString_Private_String_UriComponents_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00028FD8 File Offset: 0x000271D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 568858, RefRangeEnd = 568862, XrefRangeStart = 568771, XrefRangeEnd = 568858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseRemaining()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ParseRemaining_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0002901C File Offset: 0x0002721C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 568874, RefRangeEnd = 568876, XrefRangeStart = 568862, XrefRangeEnd = 568874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ParseSchemeCheckImplicitFile(char* uriString, ushort length, ref ParsingError err, ref Uri.Flags flags, ref UriParser syntax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uriString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &err;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &flags;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ParseSchemeCheckImplicitFile_Private_Static_UInt16_ptr_Char_UInt16_byref_ParsingError_byref_Flags_byref_UriParser_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			syntax = ((intPtr4 == 0) ? null : new UriParser(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x000290E8 File Offset: 0x000272E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568933, RefRangeEnd = 568934, XrefRangeStart = 568876, XrefRangeEnd = 568933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckKnownSchemes(long* lptr, ushort nChars, ref UriParser syntax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lptr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nChars;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckKnownSchemes_Private_Static_Boolean_ptr_Int64_UInt16_byref_UriParser_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			syntax = ((intPtr4 == 0) ? null : new UriParser(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0002918C File Offset: 0x0002738C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 568941, RefRangeEnd = 568942, XrefRangeStart = 568934, XrefRangeEnd = 568941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParsingError CheckSchemeSyntax(char* ptr, ushort length, ref UriParser syntax)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ref IntPtr ptr3 = ref ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ptr3 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckSchemeSyntax_Private_Static_ParsingError_ptr_Char_UInt16_byref_UriParser_0, 0, (void**)ptr2, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			syntax = ((intPtr4 == 0) ? null : new UriParser(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00029230 File Offset: 0x00027430
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569048, RefRangeEnd = 569049, XrefRangeStart = 568942, XrefRangeEnd = 569048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ushort CheckAuthorityHelper(char* pString, ushort idx, ushort length, ref ParsingError err, ref Uri.Flags flags, UriParser syntax, ref string newHost)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &err;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &flags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(newHost);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckAuthorityHelper_Private_UInt16_ptr_Char_UInt16_UInt16_byref_ParsingError_byref_Flags_UriParser_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			newHost = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00029330 File Offset: 0x00027530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569049, XrefRangeEnd = 569099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckAuthorityHelperHandleDnsIri(char* pString, ushort start, int end, int startInput, bool iriParsing, bool hasUnicode, UriParser syntax, string userInfoString, ref Uri.Flags flags, ref bool justNormalized, ref string newHost, ref ParsingError err)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startInput;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iriParsing;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasUnicode;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(userInfoString);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &flags;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &justNormalized;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(newHost);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &err;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckAuthorityHelperHandleDnsIri_Private_Void_ptr_Char_UInt16_Int32_Int32_Boolean_Boolean_UriParser_String_byref_Flags_byref_Boolean_byref_String_byref_ParsingError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			newHost = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00029488 File Offset: 0x00027688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569099, XrefRangeEnd = 569122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckAuthorityHelperHandleAnyHostIri(char* pString, int startInput, int end, bool iriParsing, bool hasUnicode, UriParser syntax, ref Uri.Flags flags, ref string newHost, ref ParsingError err)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startInput;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iriParsing;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasUnicode;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &flags;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(newHost);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &err;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckAuthorityHelperHandleAnyHostIri_Private_Void_ptr_Char_Int32_Int32_Boolean_Boolean_UriParser_byref_Flags_byref_String_byref_ParsingError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			newHost = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x000295A0 File Offset: 0x000277A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569124, RefRangeEnd = 569126, XrefRangeStart = 569122, XrefRangeEnd = 569124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindEndOfComponent(string input, ref ushort idx, ushort end, char delim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_FindEndOfComponent_Private_Void_String_byref_UInt16_UInt16_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00029634 File Offset: 0x00027834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569126, XrefRangeEnd = 569127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindEndOfComponent(char* str, ref ushort idx, ushort end, char delim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_FindEndOfComponent_Private_Void_ptr_Char_byref_UInt16_UInt16_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000296C8 File Offset: 0x000278C8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 569149, RefRangeEnd = 569155, XrefRangeStart = 569127, XrefRangeEnd = 569149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri.Check CheckCanonical(char* str, ref ushort idx, ushort end, char delim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckCanonical_Private_Check_ptr_Char_byref_UInt16_UInt16_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0002976C File Offset: 0x0002796C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569200, RefRangeEnd = 569201, XrefRangeStart = 569155, XrefRangeEnd = 569200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<char> GetCanonicalPath(Il2CppStructArray<char> dest, ref int pos, UriFormat formatAs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatAs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetCanonicalPath_Private_Il2CppStructArray_1_Char_Il2CppStructArray_1_Char_byref_Int32_UriFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00029800 File Offset: 0x00027A00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569209, RefRangeEnd = 569210, XrefRangeStart = 569201, XrefRangeEnd = 569209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnescapeOnly(char* pch, int start, ref int end, char ch1, char ch2, char ch3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pch);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_UnescapeOnly_Private_Static_Void_ptr_Char_Int32_byref_Int32_Char_Char_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x000298AC File Offset: 0x00027AAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569232, RefRangeEnd = 569233, XrefRangeStart = 569210, XrefRangeEnd = 569232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> Compress(Il2CppStructArray<char> dest, ushort start, ref int destLength, UriParser syntax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_Compress_Private_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Char_UInt16_byref_Int32_UriParser_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0002994C File Offset: 0x00027B4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569241, RefRangeEnd = 569242, XrefRangeStart = 569233, XrefRangeEnd = 569241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CalculateCaseInsensitiveHashCode(string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CalculateCaseInsensitiveHashCode_Internal_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x000299A4 File Offset: 0x00027BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569242, XrefRangeEnd = 569264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CombineUri(Uri basePart, string relativePart, UriFormat uriFormat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(basePart);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(relativePart);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CombineUri_Private_Static_String_Uri_String_UriFormat_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00029A24 File Offset: 0x00027C24
		public unsafe bool HasAuthority
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 569264, RefRangeEnd = 569266, XrefRangeStart = 569264, XrefRangeEnd = 569264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_get_HasAuthority_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00029A74 File Offset: 0x00027C74
		[CallerCount(0)]
		public unsafe static bool IsLWS(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsLWS_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00029AC8 File Offset: 0x00027CC8
		[CallerCount(0)]
		public unsafe static bool IsAsciiLetter(char character)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref character;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsAsciiLetter_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00029B1C File Offset: 0x00027D1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569269, RefRangeEnd = 569271, XrefRangeStart = 569266, XrefRangeEnd = 569269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAsciiLetterOrDigit(char character)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref character;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsAsciiLetterOrDigit_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00029B70 File Offset: 0x00027D70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569271, RefRangeEnd = 569272, XrefRangeStart = 569271, XrefRangeEnd = 569271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBidiControlCharacter(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsBidiControlCharacter_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00029BC4 File Offset: 0x00027DC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569280, RefRangeEnd = 569282, XrefRangeStart = 569272, XrefRangeEnd = 569280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string StripBidiControlCharacter(char* strToClean, int start, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(strToClean);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_StripBidiControlCharacter_Internal_Static_String_ptr_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00029C40 File Offset: 0x00027E40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569290, RefRangeEnd = 569292, XrefRangeStart = 569282, XrefRangeEnd = 569290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateThis(string uri, bool dontEscape, UriKind uriKind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dontEscape;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CreateThis_Private_Void_String_Boolean_UriKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00029CC0 File Offset: 0x00027EC0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 569299, RefRangeEnd = 569306, XrefRangeStart = 569292, XrefRangeEnd = 569299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeUri(ParsingError err, UriKind uriKind, out UriFormatException e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref err;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriKind;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_InitializeUri_Private_Void_ParsingError_UriKind_byref_UriFormatException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			e = ((intPtr4 == 0) ? null : new UriFormatException(intPtr4));
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00029D58 File Offset: 0x00027F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569306, XrefRangeEnd = 569307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForConfigLoad(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckForConfigLoad_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00029DC0 File Offset: 0x00027FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569307, XrefRangeEnd = 569314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForUnicode(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckForUnicode_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00029E28 File Offset: 0x00028028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569314, XrefRangeEnd = 569328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForEscapedUnreserved(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CheckForEscapedUnreserved_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00029E90 File Offset: 0x00028090
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 569335, RefRangeEnd = 569366, XrefRangeStart = 569328, XrefRangeEnd = 569335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryCreate(string uriString, UriKind uriKind, out Uri result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriKind;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_String_UriKind_byref_Uri_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new Uri(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00029F2C File Offset: 0x0002812C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569398, RefRangeEnd = 569399, XrefRangeStart = 569366, XrefRangeEnd = 569398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryCreate(Uri baseUri, string relativeUri, out Uri result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(relativeUri);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_Uri_String_byref_Uri_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new Uri(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00029FCC File Offset: 0x000281CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569399, XrefRangeEnd = 569415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryCreate(Uri baseUri, Uri relativeUri, out Uri result)
		{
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_Uri_Uri_byref_Uri_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new Uri(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0002A06C File Offset: 0x0002826C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 569417, RefRangeEnd = 569437, XrefRangeStart = 569415, XrefRangeEnd = 569417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetComponents(UriComponents components, UriFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref components;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetComponents_Public_String_UriComponents_UriFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0002A0DC File Offset: 0x000282DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569437, XrefRangeEnd = 569441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsWellFormedOriginalString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsWellFormedOriginalString_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0002A12C File Offset: 0x0002832C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569441, XrefRangeEnd = 569453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWellFormedUriString(string uriString, UriKind uriKind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsWellFormedUriString_Public_Static_Boolean_String_UriKind_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0002A198 File Offset: 0x00028398
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569464, RefRangeEnd = 569466, XrefRangeStart = 569453, XrefRangeEnd = 569464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalIsWellFormedOriginalString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_InternalIsWellFormedOriginalString_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0002A1E8 File Offset: 0x000283E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 569477, RefRangeEnd = 569480, XrefRangeStart = 569466, XrefRangeEnd = 569477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UnescapeDataString(string stringToUnescape)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringToUnescape);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_UnescapeDataString_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0002A23C File Offset: 0x0002843C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 569486, RefRangeEnd = 569489, XrefRangeStart = 569480, XrefRangeEnd = 569486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EscapeUriString(string stringToEscape)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringToEscape);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_EscapeUriString_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0002A290 File Offset: 0x00028490
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 569495, RefRangeEnd = 569507, XrefRangeStart = 569489, XrefRangeEnd = 569495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EscapeDataString(string stringToEscape)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringToEscape);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_EscapeDataString_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0002A2E4 File Offset: 0x000284E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569507, XrefRangeEnd = 569509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string EscapeUnescapeIri(string input, int start, int end, UriComponents component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref component;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_EscapeUnescapeIri_Internal_String_String_Int32_Int32_UriComponents_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0002A380 File Offset: 0x00028580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569509, XrefRangeEnd = 569512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Uri(Uri.Flags flags, UriParser uriParser, string uri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uriParser);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr__ctor_Private_Void_Flags_UriParser_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0002A410 File Offset: 0x00028610
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 569531, RefRangeEnd = 569538, XrefRangeStart = 569512, XrefRangeEnd = 569531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Uri CreateHelper(string uriString, bool dontEscape, UriKind uriKind, ref UriFormatException e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dontEscape;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriKind;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(e);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CreateHelper_Internal_Static_Uri_String_Boolean_UriKind_byref_UriFormatException_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			e = ((intPtr4 == 0) ? null : new UriFormatException(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr5) : null;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0002A4CC File Offset: 0x000286CC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 569552, RefRangeEnd = 569558, XrefRangeStart = 569538, XrefRangeEnd = 569552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Uri ResolveHelper(Uri baseUri, Uri relativeUri, ref string newUriString, ref bool userEscaped, out UriFormatException e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(relativeUri);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(newUriString);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &userEscaped;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_ResolveHelper_Internal_Static_Uri_Uri_Uri_byref_String_byref_Boolean_byref_UriFormatException_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			newUriString = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr5 = intPtr2;
			e = ((intPtr5 == 0) ? null : new UriFormatException(intPtr5));
			IntPtr intPtr6 = intPtr3;
			return (intPtr6 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr6) : null;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0002A5B8 File Offset: 0x000287B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569558, XrefRangeEnd = 569568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetRelativeSerializationString(UriFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetRelativeSerializationString_Private_String_UriFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0002A618 File Offset: 0x00028818
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569575, RefRangeEnd = 569577, XrefRangeStart = 569568, XrefRangeEnd = 569575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetComponentsHelper(UriComponents uriComponents, UriFormat uriFormat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uriComponents;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_GetComponentsHelper_Internal_String_UriComponents_UriFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0002A688 File Offset: 0x00028888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569580, RefRangeEnd = 569581, XrefRangeStart = 569577, XrefRangeEnd = 569580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBaseOf(Uri uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsBaseOf_Public_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0002A6F0 File Offset: 0x000288F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569598, RefRangeEnd = 569600, XrefRangeStart = 569581, XrefRangeEnd = 569598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBaseOfHelper(Uri uriLink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uriLink);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_IsBaseOfHelper_Internal_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0002A758 File Offset: 0x00028958
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569610, RefRangeEnd = 569612, XrefRangeStart = 569600, XrefRangeEnd = 569610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateThisFromUri(Uri otherUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(otherUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.NativeMethodInfoPtr_CreateThisFromUri_Private_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0002A7B4 File Offset: 0x000289B4
		// Note: this type is marked as 'beforefieldinit'.
		static Uri()
		{
			Il2CppClassPointerStore<Uri>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "Uri");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Uri>.NativeClassPtr);
			Uri.NativeFieldInfoPtr_UriSchemeFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeFile");
			Uri.NativeFieldInfoPtr_UriSchemeFtp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeFtp");
			Uri.NativeFieldInfoPtr_UriSchemeGopher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeGopher");
			Uri.NativeFieldInfoPtr_UriSchemeHttp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeHttp");
			Uri.NativeFieldInfoPtr_UriSchemeHttps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeHttps");
			Uri.NativeFieldInfoPtr_UriSchemeWs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeWs");
			Uri.NativeFieldInfoPtr_UriSchemeWss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeWss");
			Uri.NativeFieldInfoPtr_UriSchemeMailto = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeMailto");
			Uri.NativeFieldInfoPtr_UriSchemeNews = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeNews");
			Uri.NativeFieldInfoPtr_UriSchemeNntp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeNntp");
			Uri.NativeFieldInfoPtr_UriSchemeNetTcp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeNetTcp");
			Uri.NativeFieldInfoPtr_UriSchemeNetPipe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriSchemeNetPipe");
			Uri.NativeFieldInfoPtr_SchemeDelimiter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "SchemeDelimiter");
			Uri.NativeFieldInfoPtr_c_Max16BitUtf8SequenceLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "c_Max16BitUtf8SequenceLength");
			Uri.NativeFieldInfoPtr_c_MaxUriBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "c_MaxUriBufferSize");
			Uri.NativeFieldInfoPtr_c_MaxUriSchemeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "c_MaxUriSchemeName");
			Uri.NativeFieldInfoPtr_m_String = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "m_String");
			Uri.NativeFieldInfoPtr_m_originalUnicodeString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "m_originalUnicodeString");
			Uri.NativeFieldInfoPtr_m_Syntax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "m_Syntax");
			Uri.NativeFieldInfoPtr_m_DnsSafeHost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "m_DnsSafeHost");
			Uri.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "m_Flags");
			Uri.NativeFieldInfoPtr_m_Info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "m_Info");
			Uri.NativeFieldInfoPtr_m_iriParsing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "m_iriParsing");
			Uri.NativeFieldInfoPtr_s_ConfigInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "s_ConfigInitialized");
			Uri.NativeFieldInfoPtr_s_ConfigInitializing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "s_ConfigInitializing");
			Uri.NativeFieldInfoPtr_s_IdnScope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "s_IdnScope");
			Uri.NativeFieldInfoPtr_s_IriParsing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "s_IriParsing");
			Uri.NativeFieldInfoPtr_useDotNetRelativeOrAbsolute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "useDotNetRelativeOrAbsolute");
			Uri.NativeFieldInfoPtr_DotNetRelativeOrAbsolute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "DotNetRelativeOrAbsolute");
			Uri.NativeFieldInfoPtr_IsWindowsFileSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "IsWindowsFileSystem");
			Uri.NativeFieldInfoPtr_s_initLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "s_initLock");
			Uri.NativeFieldInfoPtr_V1ToStringUnescape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "V1ToStringUnescape");
			Uri.NativeFieldInfoPtr_c_DummyChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "c_DummyChar");
			Uri.NativeFieldInfoPtr_c_EOL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "c_EOL");
			Uri.NativeFieldInfoPtr_HexLowerChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "HexLowerChars");
			Uri.NativeFieldInfoPtr__WSchars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri>.NativeClassPtr, "_WSchars");
			Uri.NativeMethodInfoPtr_get_IsImplicitFile_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664201);
			Uri.NativeMethodInfoPtr_get_IsUncOrDosPath_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664202);
			Uri.NativeMethodInfoPtr_get_IsDosPath_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664203);
			Uri.NativeMethodInfoPtr_get_IsUncPath_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664204);
			Uri.NativeMethodInfoPtr_get_HostType_Private_get_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664205);
			Uri.NativeMethodInfoPtr_get_Syntax_Private_get_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664206);
			Uri.NativeMethodInfoPtr_get_IsNotAbsoluteUri_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664207);
			Uri.NativeMethodInfoPtr_IriParsingStatic_Internal_Static_Boolean_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664208);
			Uri.NativeMethodInfoPtr_get_AllowIdn_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664209);
			Uri.NativeMethodInfoPtr_AllowIdnStatic_Private_Boolean_UriParser_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664210);
			Uri.NativeMethodInfoPtr_IsIntranet_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664211);
			Uri.NativeMethodInfoPtr_get_UserDrivenParsing_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664212);
			Uri.NativeMethodInfoPtr_SetUserDrivenParsing_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664213);
			Uri.NativeMethodInfoPtr_get_SecuredPathIndex_Private_get_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664214);
			Uri.NativeMethodInfoPtr_NotAny_Private_Boolean_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664215);
			Uri.NativeMethodInfoPtr_InFact_Private_Boolean_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664216);
			Uri.NativeMethodInfoPtr_StaticNotAny_Private_Static_Boolean_Flags_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664217);
			Uri.NativeMethodInfoPtr_StaticInFact_Private_Static_Boolean_Flags_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664218);
			Uri.NativeMethodInfoPtr_EnsureUriInfo_Private_UriInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664219);
			Uri.NativeMethodInfoPtr_EnsureParseRemaining_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664220);
			Uri.NativeMethodInfoPtr_EnsureHostString_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664221);
			Uri.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664222);
			Uri.NativeMethodInfoPtr__ctor_Public_Void_String_UriKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664223);
			Uri.NativeMethodInfoPtr__ctor_Public_Void_Uri_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664224);
			Uri.NativeMethodInfoPtr_CreateUri_Private_Void_Uri_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664225);
			Uri.NativeMethodInfoPtr__ctor_Public_Void_Uri_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664226);
			Uri.NativeMethodInfoPtr_GetCombinedString_Private_Static_ParsingError_Uri_String_Boolean_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664227);
			Uri.NativeMethodInfoPtr_GetException_Private_Static_UriFormatException_ParsingError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664228);
			Uri.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664229);
			Uri.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664230);
			Uri.NativeMethodInfoPtr_GetObjectData_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664231);
			Uri.NativeMethodInfoPtr_get_AbsolutePath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664232);
			Uri.NativeMethodInfoPtr_get_PrivateAbsolutePath_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664233);
			Uri.NativeMethodInfoPtr_get_AbsoluteUri_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664234);
			Uri.NativeMethodInfoPtr_get_LocalPath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664235);
			Uri.NativeMethodInfoPtr_get_Authority_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664236);
			Uri.NativeMethodInfoPtr_get_HostNameType_Public_get_UriHostNameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664237);
			Uri.NativeMethodInfoPtr_get_IsDefaultPort_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664238);
			Uri.NativeMethodInfoPtr_get_IsFile_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664239);
			Uri.NativeMethodInfoPtr_get_IsLoopback_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664240);
			Uri.NativeMethodInfoPtr_get_PathAndQuery_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664241);
			Uri.NativeMethodInfoPtr_get_Segments_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664242);
			Uri.NativeMethodInfoPtr_get_IsUnc_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664243);
			Uri.NativeMethodInfoPtr_get_Host_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664244);
			Uri.NativeMethodInfoPtr_StaticIsFile_Private_Static_Boolean_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664245);
			Uri.NativeMethodInfoPtr_get_InitializeLock_Private_Static_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664246);
			Uri.NativeMethodInfoPtr_InitializeUriConfig_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664247);
			Uri.NativeMethodInfoPtr_GetLocalPath_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664248);
			Uri.NativeMethodInfoPtr_get_Port_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664249);
			Uri.NativeMethodInfoPtr_get_Query_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664250);
			Uri.NativeMethodInfoPtr_get_Fragment_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664251);
			Uri.NativeMethodInfoPtr_get_Scheme_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664252);
			Uri.NativeMethodInfoPtr_get_OriginalStringSwitched_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664253);
			Uri.NativeMethodInfoPtr_get_OriginalString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664254);
			Uri.NativeMethodInfoPtr_get_DnsSafeHost_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664255);
			Uri.NativeMethodInfoPtr_get_IsAbsoluteUri_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664256);
			Uri.NativeMethodInfoPtr_get_UserEscaped_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664257);
			Uri.NativeMethodInfoPtr_get_UserInfo_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664258);
			Uri.NativeMethodInfoPtr_IsGenDelim_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664259);
			Uri.NativeMethodInfoPtr_CheckSchemeName_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664260);
			Uri.NativeMethodInfoPtr_IsHexDigit_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664261);
			Uri.NativeMethodInfoPtr_FromHex_Public_Static_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664262);
			Uri.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664263);
			Uri.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664264);
			Uri.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Uri_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664265);
			Uri.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Uri_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664266);
			Uri.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664267);
			Uri.NativeMethodInfoPtr_CheckForColonInFirstPathSegment_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664268);
			Uri.NativeMethodInfoPtr_InternalEscapeString_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664269);
			Uri.NativeMethodInfoPtr_ParseScheme_Private_Static_ParsingError_String_byref_Flags_byref_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664270);
			Uri.NativeMethodInfoPtr_ParseMinimal_Internal_UriFormatException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664271);
			Uri.NativeMethodInfoPtr_PrivateParseMinimal_Private_ParsingError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664272);
			Uri.NativeMethodInfoPtr_PrivateParseMinimalIri_Private_Void_String_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664273);
			Uri.NativeMethodInfoPtr_CreateUriInfo_Private_Void_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664274);
			Uri.NativeMethodInfoPtr_CreateHostString_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664275);
			Uri.NativeMethodInfoPtr_CreateHostStringHelper_Private_Static_String_String_UInt16_UInt16_byref_Flags_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664276);
			Uri.NativeMethodInfoPtr_GetHostViaCustomSyntax_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664277);
			Uri.NativeMethodInfoPtr_GetParts_Internal_String_UriComponents_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664278);
			Uri.NativeMethodInfoPtr_GetEscapedParts_Private_String_UriComponents_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664279);
			Uri.NativeMethodInfoPtr_GetUnescapedParts_Private_String_UriComponents_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664280);
			Uri.NativeMethodInfoPtr_ReCreateParts_Private_String_UriComponents_UInt16_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664281);
			Uri.NativeMethodInfoPtr_GetUriPartsFromUserString_Private_String_UriComponents_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664282);
			Uri.NativeMethodInfoPtr_ParseRemaining_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664283);
			Uri.NativeMethodInfoPtr_ParseSchemeCheckImplicitFile_Private_Static_UInt16_ptr_Char_UInt16_byref_ParsingError_byref_Flags_byref_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664284);
			Uri.NativeMethodInfoPtr_CheckKnownSchemes_Private_Static_Boolean_ptr_Int64_UInt16_byref_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664285);
			Uri.NativeMethodInfoPtr_CheckSchemeSyntax_Private_Static_ParsingError_ptr_Char_UInt16_byref_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664286);
			Uri.NativeMethodInfoPtr_CheckAuthorityHelper_Private_UInt16_ptr_Char_UInt16_UInt16_byref_ParsingError_byref_Flags_UriParser_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664287);
			Uri.NativeMethodInfoPtr_CheckAuthorityHelperHandleDnsIri_Private_Void_ptr_Char_UInt16_Int32_Int32_Boolean_Boolean_UriParser_String_byref_Flags_byref_Boolean_byref_String_byref_ParsingError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664288);
			Uri.NativeMethodInfoPtr_CheckAuthorityHelperHandleAnyHostIri_Private_Void_ptr_Char_Int32_Int32_Boolean_Boolean_UriParser_byref_Flags_byref_String_byref_ParsingError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664289);
			Uri.NativeMethodInfoPtr_FindEndOfComponent_Private_Void_String_byref_UInt16_UInt16_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664290);
			Uri.NativeMethodInfoPtr_FindEndOfComponent_Private_Void_ptr_Char_byref_UInt16_UInt16_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664291);
			Uri.NativeMethodInfoPtr_CheckCanonical_Private_Check_ptr_Char_byref_UInt16_UInt16_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664292);
			Uri.NativeMethodInfoPtr_GetCanonicalPath_Private_Il2CppStructArray_1_Char_Il2CppStructArray_1_Char_byref_Int32_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664293);
			Uri.NativeMethodInfoPtr_UnescapeOnly_Private_Static_Void_ptr_Char_Int32_byref_Int32_Char_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664294);
			Uri.NativeMethodInfoPtr_Compress_Private_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Char_UInt16_byref_Int32_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664295);
			Uri.NativeMethodInfoPtr_CalculateCaseInsensitiveHashCode_Internal_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664296);
			Uri.NativeMethodInfoPtr_CombineUri_Private_Static_String_Uri_String_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664297);
			Uri.NativeMethodInfoPtr_get_HasAuthority_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664298);
			Uri.NativeMethodInfoPtr_IsLWS_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664299);
			Uri.NativeMethodInfoPtr_IsAsciiLetter_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664300);
			Uri.NativeMethodInfoPtr_IsAsciiLetterOrDigit_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664301);
			Uri.NativeMethodInfoPtr_IsBidiControlCharacter_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664302);
			Uri.NativeMethodInfoPtr_StripBidiControlCharacter_Internal_Static_String_ptr_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664303);
			Uri.NativeMethodInfoPtr_CreateThis_Private_Void_String_Boolean_UriKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664304);
			Uri.NativeMethodInfoPtr_InitializeUri_Private_Void_ParsingError_UriKind_byref_UriFormatException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664305);
			Uri.NativeMethodInfoPtr_CheckForConfigLoad_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664306);
			Uri.NativeMethodInfoPtr_CheckForUnicode_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664307);
			Uri.NativeMethodInfoPtr_CheckForEscapedUnreserved_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664308);
			Uri.NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_String_UriKind_byref_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664309);
			Uri.NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_Uri_String_byref_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664310);
			Uri.NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_Uri_Uri_byref_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664311);
			Uri.NativeMethodInfoPtr_GetComponents_Public_String_UriComponents_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664312);
			Uri.NativeMethodInfoPtr_IsWellFormedOriginalString_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664313);
			Uri.NativeMethodInfoPtr_IsWellFormedUriString_Public_Static_Boolean_String_UriKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664314);
			Uri.NativeMethodInfoPtr_InternalIsWellFormedOriginalString_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664315);
			Uri.NativeMethodInfoPtr_UnescapeDataString_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664316);
			Uri.NativeMethodInfoPtr_EscapeUriString_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664317);
			Uri.NativeMethodInfoPtr_EscapeDataString_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664318);
			Uri.NativeMethodInfoPtr_EscapeUnescapeIri_Internal_String_String_Int32_Int32_UriComponents_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664319);
			Uri.NativeMethodInfoPtr__ctor_Private_Void_Flags_UriParser_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664320);
			Uri.NativeMethodInfoPtr_CreateHelper_Internal_Static_Uri_String_Boolean_UriKind_byref_UriFormatException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664321);
			Uri.NativeMethodInfoPtr_ResolveHelper_Internal_Static_Uri_Uri_Uri_byref_String_byref_Boolean_byref_UriFormatException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664322);
			Uri.NativeMethodInfoPtr_GetRelativeSerializationString_Private_String_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664323);
			Uri.NativeMethodInfoPtr_GetComponentsHelper_Internal_String_UriComponents_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664324);
			Uri.NativeMethodInfoPtr_IsBaseOf_Public_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664325);
			Uri.NativeMethodInfoPtr_IsBaseOfHelper_Internal_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664326);
			Uri.NativeMethodInfoPtr_CreateThisFromUri_Private_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri>.NativeClassPtr, 100664327);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0000257C File Offset: 0x0000077C
		public Uri(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0002B4A0 File Offset: 0x000296A0
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x0002B4C0 File Offset: 0x000296C0
		public unsafe static string UriSchemeFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x0002B4D8 File Offset: 0x000296D8
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x0002B4F8 File Offset: 0x000296F8
		public unsafe static string UriSchemeFtp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeFtp, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeFtp, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x0002B510 File Offset: 0x00029710
		// (set) Token: 0x060007ED RID: 2029 RVA: 0x0002B530 File Offset: 0x00029730
		public unsafe static string UriSchemeGopher
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeGopher, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeGopher, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0002B548 File Offset: 0x00029748
		// (set) Token: 0x060007EF RID: 2031 RVA: 0x0002B568 File Offset: 0x00029768
		public unsafe static string UriSchemeHttp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeHttp, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeHttp, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x0002B580 File Offset: 0x00029780
		// (set) Token: 0x060007F1 RID: 2033 RVA: 0x0002B5A0 File Offset: 0x000297A0
		public unsafe static string UriSchemeHttps
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeHttps, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeHttps, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0002B5B8 File Offset: 0x000297B8
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x0002B5D8 File Offset: 0x000297D8
		public unsafe static string UriSchemeWs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeWs, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeWs, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0002B5F0 File Offset: 0x000297F0
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x0002B610 File Offset: 0x00029810
		public unsafe static string UriSchemeWss
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeWss, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeWss, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0002B628 File Offset: 0x00029828
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x0002B648 File Offset: 0x00029848
		public unsafe static string UriSchemeMailto
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeMailto, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeMailto, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0002B660 File Offset: 0x00029860
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x0002B680 File Offset: 0x00029880
		public unsafe static string UriSchemeNews
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeNews, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeNews, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0002B698 File Offset: 0x00029898
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x0002B6B8 File Offset: 0x000298B8
		public unsafe static string UriSchemeNntp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeNntp, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeNntp, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x0002B6D0 File Offset: 0x000298D0
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x0002B6F0 File Offset: 0x000298F0
		public unsafe static string UriSchemeNetTcp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeNetTcp, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeNetTcp, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x0002B708 File Offset: 0x00029908
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x0002B728 File Offset: 0x00029928
		public unsafe static string UriSchemeNetPipe
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_UriSchemeNetPipe, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_UriSchemeNetPipe, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0002B740 File Offset: 0x00029940
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x0002B760 File Offset: 0x00029960
		public unsafe static string SchemeDelimiter
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_SchemeDelimiter, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_SchemeDelimiter, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x0002B778 File Offset: 0x00029978
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x0002B796 File Offset: 0x00029996
		public unsafe static int c_Max16BitUtf8SequenceLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_c_Max16BitUtf8SequenceLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_c_Max16BitUtf8SequenceLength, (void*)(&value));
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x0002B7A8 File Offset: 0x000299A8
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x0002B7C6 File Offset: 0x000299C6
		public unsafe static int c_MaxUriBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_c_MaxUriBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_c_MaxUriBufferSize, (void*)(&value));
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0002B7D8 File Offset: 0x000299D8
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x0002B7F6 File Offset: 0x000299F6
		public unsafe static int c_MaxUriSchemeName
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_c_MaxUriSchemeName, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_c_MaxUriSchemeName, (void*)(&value));
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x0002B808 File Offset: 0x00029A08
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x0002B831 File Offset: 0x00029A31
		public unsafe string m_String
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_String);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_String), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0002B858 File Offset: 0x00029A58
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x0002B881 File Offset: 0x00029A81
		public unsafe string m_originalUnicodeString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_originalUnicodeString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_originalUnicodeString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0002B8A8 File Offset: 0x00029AA8
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x0002B8DC File Offset: 0x00029ADC
		public unsafe UriParser m_Syntax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_Syntax);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_Syntax), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0002B904 File Offset: 0x00029B04
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x0002B92D File Offset: 0x00029B2D
		public unsafe string m_DnsSafeHost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_DnsSafeHost);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_DnsSafeHost), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0002B954 File Offset: 0x00029B54
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x0002B97C File Offset: 0x00029B7C
		public unsafe Uri.Flags m_Flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_Flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_Flags)) = value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0002B9A0 File Offset: 0x00029BA0
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x0002B9D4 File Offset: 0x00029BD4
		public unsafe Uri.UriInfo m_Info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_Info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri.UriInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_Info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x0002B9FC File Offset: 0x00029BFC
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x0002BA24 File Offset: 0x00029C24
		public unsafe bool m_iriParsing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_iriParsing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.NativeFieldInfoPtr_m_iriParsing)) = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x0002BA48 File Offset: 0x00029C48
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x0002BA66 File Offset: 0x00029C66
		public unsafe static bool s_ConfigInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_s_ConfigInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_s_ConfigInitialized, (void*)(&value));
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0002BA78 File Offset: 0x00029C78
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x0002BA96 File Offset: 0x00029C96
		public unsafe static bool s_ConfigInitializing
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_s_ConfigInitializing, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_s_ConfigInitializing, (void*)(&value));
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0002BAA8 File Offset: 0x00029CA8
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x0002BAC6 File Offset: 0x00029CC6
		public unsafe static UriIdnScope s_IdnScope
		{
			get
			{
				UriIdnScope uriIdnScope;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_s_IdnScope, (void*)(&uriIdnScope));
				return uriIdnScope;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_s_IdnScope, (void*)(&value));
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x0002BAD8 File Offset: 0x00029CD8
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x0002BAF6 File Offset: 0x00029CF6
		public unsafe static bool s_IriParsing
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_s_IriParsing, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_s_IriParsing, (void*)(&value));
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x0002BB08 File Offset: 0x00029D08
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x0002BB26 File Offset: 0x00029D26
		public unsafe static bool useDotNetRelativeOrAbsolute
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_useDotNetRelativeOrAbsolute, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_useDotNetRelativeOrAbsolute, (void*)(&value));
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0002BB38 File Offset: 0x00029D38
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x0002BB56 File Offset: 0x00029D56
		public unsafe static UriKind DotNetRelativeOrAbsolute
		{
			get
			{
				UriKind uriKind;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_DotNetRelativeOrAbsolute, (void*)(&uriKind));
				return uriKind;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_DotNetRelativeOrAbsolute, (void*)(&value));
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x0002BB68 File Offset: 0x00029D68
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x0002BB86 File Offset: 0x00029D86
		public unsafe static bool IsWindowsFileSystem
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_IsWindowsFileSystem, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_IsWindowsFileSystem, (void*)(&value));
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0002BB98 File Offset: 0x00029D98
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x0002BBC3 File Offset: 0x00029DC3
		public unsafe static Object s_initLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_s_initLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_s_initLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x0002BBD8 File Offset: 0x00029DD8
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x0002BBF6 File Offset: 0x00029DF6
		public unsafe static UriFormat V1ToStringUnescape
		{
			get
			{
				UriFormat uriFormat;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_V1ToStringUnescape, (void*)(&uriFormat));
				return uriFormat;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_V1ToStringUnescape, (void*)(&value));
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x0002BC08 File Offset: 0x00029E08
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x0002BC26 File Offset: 0x00029E26
		public unsafe static char c_DummyChar
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_c_DummyChar, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_c_DummyChar, (void*)(&value));
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0002BC38 File Offset: 0x00029E38
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x0002BC56 File Offset: 0x00029E56
		public unsafe static char c_EOL
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_c_EOL, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_c_EOL, (void*)(&value));
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x0002BC68 File Offset: 0x00029E68
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x0002BC93 File Offset: 0x00029E93
		public unsafe static Il2CppStructArray<char> HexLowerChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr_HexLowerChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr_HexLowerChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x0002BCA8 File Offset: 0x00029EA8
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x0002BCD3 File Offset: 0x00029ED3
		public unsafe static Il2CppStructArray<char> _WSchars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Uri.NativeFieldInfoPtr__WSchars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Uri.NativeFieldInfoPtr__WSchars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400058D RID: 1421
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeFile;

		// Token: 0x0400058E RID: 1422
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeFtp;

		// Token: 0x0400058F RID: 1423
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeGopher;

		// Token: 0x04000590 RID: 1424
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeHttp;

		// Token: 0x04000591 RID: 1425
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeHttps;

		// Token: 0x04000592 RID: 1426
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeWs;

		// Token: 0x04000593 RID: 1427
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeWss;

		// Token: 0x04000594 RID: 1428
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeMailto;

		// Token: 0x04000595 RID: 1429
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeNews;

		// Token: 0x04000596 RID: 1430
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeNntp;

		// Token: 0x04000597 RID: 1431
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeNetTcp;

		// Token: 0x04000598 RID: 1432
		private static readonly IntPtr NativeFieldInfoPtr_UriSchemeNetPipe;

		// Token: 0x04000599 RID: 1433
		private static readonly IntPtr NativeFieldInfoPtr_SchemeDelimiter;

		// Token: 0x0400059A RID: 1434
		private static readonly IntPtr NativeFieldInfoPtr_c_Max16BitUtf8SequenceLength;

		// Token: 0x0400059B RID: 1435
		private static readonly IntPtr NativeFieldInfoPtr_c_MaxUriBufferSize;

		// Token: 0x0400059C RID: 1436
		private static readonly IntPtr NativeFieldInfoPtr_c_MaxUriSchemeName;

		// Token: 0x0400059D RID: 1437
		private static readonly IntPtr NativeFieldInfoPtr_m_String;

		// Token: 0x0400059E RID: 1438
		private static readonly IntPtr NativeFieldInfoPtr_m_originalUnicodeString;

		// Token: 0x0400059F RID: 1439
		private static readonly IntPtr NativeFieldInfoPtr_m_Syntax;

		// Token: 0x040005A0 RID: 1440
		private static readonly IntPtr NativeFieldInfoPtr_m_DnsSafeHost;

		// Token: 0x040005A1 RID: 1441
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x040005A2 RID: 1442
		private static readonly IntPtr NativeFieldInfoPtr_m_Info;

		// Token: 0x040005A3 RID: 1443
		private static readonly IntPtr NativeFieldInfoPtr_m_iriParsing;

		// Token: 0x040005A4 RID: 1444
		private static readonly IntPtr NativeFieldInfoPtr_s_ConfigInitialized;

		// Token: 0x040005A5 RID: 1445
		private static readonly IntPtr NativeFieldInfoPtr_s_ConfigInitializing;

		// Token: 0x040005A6 RID: 1446
		private static readonly IntPtr NativeFieldInfoPtr_s_IdnScope;

		// Token: 0x040005A7 RID: 1447
		private static readonly IntPtr NativeFieldInfoPtr_s_IriParsing;

		// Token: 0x040005A8 RID: 1448
		private static readonly IntPtr NativeFieldInfoPtr_useDotNetRelativeOrAbsolute;

		// Token: 0x040005A9 RID: 1449
		private static readonly IntPtr NativeFieldInfoPtr_DotNetRelativeOrAbsolute;

		// Token: 0x040005AA RID: 1450
		private static readonly IntPtr NativeFieldInfoPtr_IsWindowsFileSystem;

		// Token: 0x040005AB RID: 1451
		private static readonly IntPtr NativeFieldInfoPtr_s_initLock;

		// Token: 0x040005AC RID: 1452
		private static readonly IntPtr NativeFieldInfoPtr_V1ToStringUnescape;

		// Token: 0x040005AD RID: 1453
		private static readonly IntPtr NativeFieldInfoPtr_c_DummyChar;

		// Token: 0x040005AE RID: 1454
		private static readonly IntPtr NativeFieldInfoPtr_c_EOL;

		// Token: 0x040005AF RID: 1455
		private static readonly IntPtr NativeFieldInfoPtr_HexLowerChars;

		// Token: 0x040005B0 RID: 1456
		private static readonly IntPtr NativeFieldInfoPtr__WSchars;

		// Token: 0x040005B1 RID: 1457
		private static readonly IntPtr NativeMethodInfoPtr_get_IsImplicitFile_Private_get_Boolean_0;

		// Token: 0x040005B2 RID: 1458
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUncOrDosPath_Private_get_Boolean_0;

		// Token: 0x040005B3 RID: 1459
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDosPath_Private_get_Boolean_0;

		// Token: 0x040005B4 RID: 1460
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUncPath_Private_get_Boolean_0;

		// Token: 0x040005B5 RID: 1461
		private static readonly IntPtr NativeMethodInfoPtr_get_HostType_Private_get_Flags_0;

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeMethodInfoPtr_get_Syntax_Private_get_UriParser_0;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNotAbsoluteUri_Private_get_Boolean_0;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeMethodInfoPtr_IriParsingStatic_Internal_Static_Boolean_UriParser_0;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowIdn_Private_get_Boolean_0;

		// Token: 0x040005BA RID: 1466
		private static readonly IntPtr NativeMethodInfoPtr_AllowIdnStatic_Private_Boolean_UriParser_Flags_0;

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeMethodInfoPtr_IsIntranet_Private_Boolean_String_0;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeMethodInfoPtr_get_UserDrivenParsing_Internal_get_Boolean_0;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeMethodInfoPtr_SetUserDrivenParsing_Private_Void_0;

		// Token: 0x040005BE RID: 1470
		private static readonly IntPtr NativeMethodInfoPtr_get_SecuredPathIndex_Private_get_UInt16_0;

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeMethodInfoPtr_NotAny_Private_Boolean_Flags_0;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeMethodInfoPtr_InFact_Private_Boolean_Flags_0;

		// Token: 0x040005C1 RID: 1473
		private static readonly IntPtr NativeMethodInfoPtr_StaticNotAny_Private_Static_Boolean_Flags_Flags_0;

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeMethodInfoPtr_StaticInFact_Private_Static_Boolean_Flags_Flags_0;

		// Token: 0x040005C3 RID: 1475
		private static readonly IntPtr NativeMethodInfoPtr_EnsureUriInfo_Private_UriInfo_0;

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeMethodInfoPtr_EnsureParseRemaining_Private_Void_0;

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeMethodInfoPtr_EnsureHostString_Private_Void_Boolean_0;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_UriKind_0;

		// Token: 0x040005C8 RID: 1480
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Uri_String_0;

		// Token: 0x040005C9 RID: 1481
		private static readonly IntPtr NativeMethodInfoPtr_CreateUri_Private_Void_Uri_String_Boolean_0;

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Uri_Uri_0;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeMethodInfoPtr_GetCombinedString_Private_Static_ParsingError_Uri_String_Boolean_byref_String_0;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_GetException_Private_Static_UriFormatException_ParsingError_0;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeMethodInfoPtr_get_AbsolutePath_Public_get_String_0;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateAbsolutePath_Private_get_String_0;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeMethodInfoPtr_get_AbsoluteUri_Public_get_String_0;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalPath_Public_get_String_0;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeMethodInfoPtr_get_Authority_Public_get_String_0;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeMethodInfoPtr_get_HostNameType_Public_get_UriHostNameType_0;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDefaultPort_Public_get_Boolean_0;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFile_Public_get_Boolean_0;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLoopback_Public_get_Boolean_0;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeMethodInfoPtr_get_PathAndQuery_Public_get_String_0;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeMethodInfoPtr_get_Segments_Public_get_Il2CppStringArray_0;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUnc_Public_get_Boolean_0;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeMethodInfoPtr_get_Host_Public_get_String_0;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeMethodInfoPtr_StaticIsFile_Private_Static_Boolean_UriParser_0;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeMethodInfoPtr_get_InitializeLock_Private_Static_get_Object_0;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr_InitializeUriConfig_Private_Static_Void_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalPath_Private_String_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_get_Port_Public_get_Int32_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_get_String_0;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeMethodInfoPtr_get_Fragment_Public_get_String_0;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeMethodInfoPtr_get_Scheme_Public_get_String_0;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalStringSwitched_Private_get_Boolean_0;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalString_Public_get_String_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeMethodInfoPtr_get_DnsSafeHost_Public_get_String_0;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAbsoluteUri_Public_get_Boolean_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_get_UserEscaped_Public_get_Boolean_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_get_UserInfo_Public_get_String_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_IsGenDelim_Internal_Static_Boolean_Char_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_CheckSchemeName_Public_Static_Boolean_String_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_IsHexDigit_Public_Static_Boolean_Char_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_FromHex_Public_Static_Int32_Char_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Uri_Uri_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Uri_Uri_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_CheckForColonInFirstPathSegment_Private_Static_Boolean_String_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_InternalEscapeString_Internal_Static_String_String_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_ParseScheme_Private_Static_ParsingError_String_byref_Flags_byref_UriParser_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_ParseMinimal_Internal_UriFormatException_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_PrivateParseMinimal_Private_ParsingError_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_PrivateParseMinimalIri_Private_Void_String_UInt16_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_CreateUriInfo_Private_Void_Flags_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_CreateHostString_Private_Void_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_CreateHostStringHelper_Private_Static_String_String_UInt16_UInt16_byref_Flags_byref_String_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_GetHostViaCustomSyntax_Private_Void_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_GetParts_Internal_String_UriComponents_UriFormat_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_GetEscapedParts_Private_String_UriComponents_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_GetUnescapedParts_Private_String_UriComponents_UriFormat_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_ReCreateParts_Private_String_UriComponents_UInt16_UriFormat_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_GetUriPartsFromUserString_Private_String_UriComponents_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_ParseRemaining_Private_Void_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_ParseSchemeCheckImplicitFile_Private_Static_UInt16_ptr_Char_UInt16_byref_ParsingError_byref_Flags_byref_UriParser_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_CheckKnownSchemes_Private_Static_Boolean_ptr_Int64_UInt16_byref_UriParser_0;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeMethodInfoPtr_CheckSchemeSyntax_Private_Static_ParsingError_ptr_Char_UInt16_byref_UriParser_0;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeMethodInfoPtr_CheckAuthorityHelper_Private_UInt16_ptr_Char_UInt16_UInt16_byref_ParsingError_byref_Flags_UriParser_byref_String_0;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeMethodInfoPtr_CheckAuthorityHelperHandleDnsIri_Private_Void_ptr_Char_UInt16_Int32_Int32_Boolean_Boolean_UriParser_String_byref_Flags_byref_Boolean_byref_String_byref_ParsingError_0;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeMethodInfoPtr_CheckAuthorityHelperHandleAnyHostIri_Private_Void_ptr_Char_Int32_Int32_Boolean_Boolean_UriParser_byref_Flags_byref_String_byref_ParsingError_0;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeMethodInfoPtr_FindEndOfComponent_Private_Void_String_byref_UInt16_UInt16_Char_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_FindEndOfComponent_Private_Void_ptr_Char_byref_UInt16_UInt16_Char_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanonical_Private_Check_ptr_Char_byref_UInt16_UInt16_Char_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_GetCanonicalPath_Private_Il2CppStructArray_1_Char_Il2CppStructArray_1_Char_byref_Int32_UriFormat_0;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeMethodInfoPtr_UnescapeOnly_Private_Static_Void_ptr_Char_Int32_byref_Int32_Char_Char_Char_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeMethodInfoPtr_Compress_Private_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Char_UInt16_byref_Int32_UriParser_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeMethodInfoPtr_CalculateCaseInsensitiveHashCode_Internal_Static_Int32_String_0;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr_CombineUri_Private_Static_String_Uri_String_UriFormat_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr_get_HasAuthority_Internal_get_Boolean_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr_IsLWS_Private_Static_Boolean_Char_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_IsAsciiLetter_Private_Static_Boolean_Char_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_IsAsciiLetterOrDigit_Internal_Static_Boolean_Char_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_IsBidiControlCharacter_Internal_Static_Boolean_Char_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr_StripBidiControlCharacter_Internal_Static_String_ptr_Char_Int32_Int32_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_CreateThis_Private_Void_String_Boolean_UriKind_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_InitializeUri_Private_Void_ParsingError_UriKind_byref_UriFormatException_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_CheckForConfigLoad_Private_Boolean_String_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr_CheckForUnicode_Private_Boolean_String_0;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeMethodInfoPtr_CheckForEscapedUnreserved_Private_Boolean_String_0;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_String_UriKind_byref_Uri_0;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_Uri_String_byref_Uri_0;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeMethodInfoPtr_TryCreate_Public_Static_Boolean_Uri_Uri_byref_Uri_0;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeMethodInfoPtr_GetComponents_Public_String_UriComponents_UriFormat_0;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeMethodInfoPtr_IsWellFormedOriginalString_Public_Boolean_0;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeMethodInfoPtr_IsWellFormedUriString_Public_Static_Boolean_String_UriKind_0;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsWellFormedOriginalString_Internal_Boolean_0;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeMethodInfoPtr_UnescapeDataString_Public_Static_String_String_0;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeMethodInfoPtr_EscapeUriString_Public_Static_String_String_0;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeMethodInfoPtr_EscapeDataString_Public_Static_String_String_0;

		// Token: 0x04000627 RID: 1575
		private static readonly IntPtr NativeMethodInfoPtr_EscapeUnescapeIri_Internal_String_String_Int32_Int32_UriComponents_0;

		// Token: 0x04000628 RID: 1576
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Flags_UriParser_String_0;

		// Token: 0x04000629 RID: 1577
		private static readonly IntPtr NativeMethodInfoPtr_CreateHelper_Internal_Static_Uri_String_Boolean_UriKind_byref_UriFormatException_0;

		// Token: 0x0400062A RID: 1578
		private static readonly IntPtr NativeMethodInfoPtr_ResolveHelper_Internal_Static_Uri_Uri_Uri_byref_String_byref_Boolean_byref_UriFormatException_0;

		// Token: 0x0400062B RID: 1579
		private static readonly IntPtr NativeMethodInfoPtr_GetRelativeSerializationString_Private_String_UriFormat_0;

		// Token: 0x0400062C RID: 1580
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentsHelper_Internal_String_UriComponents_UriFormat_0;

		// Token: 0x0400062D RID: 1581
		private static readonly IntPtr NativeMethodInfoPtr_IsBaseOf_Public_Boolean_Uri_0;

		// Token: 0x0400062E RID: 1582
		private static readonly IntPtr NativeMethodInfoPtr_IsBaseOfHelper_Internal_Boolean_Uri_0;

		// Token: 0x0400062F RID: 1583
		private static readonly IntPtr NativeMethodInfoPtr_CreateThisFromUri_Private_Void_Uri_0;

		// Token: 0x020000BA RID: 186
		[Flags]
		public enum Flags : ulong
		{
			// Token: 0x04000631 RID: 1585
			Zero = 0UL,
			// Token: 0x04000632 RID: 1586
			SchemeNotCanonical = 1UL,
			// Token: 0x04000633 RID: 1587
			UserNotCanonical = 2UL,
			// Token: 0x04000634 RID: 1588
			HostNotCanonical = 4UL,
			// Token: 0x04000635 RID: 1589
			PortNotCanonical = 8UL,
			// Token: 0x04000636 RID: 1590
			PathNotCanonical = 16UL,
			// Token: 0x04000637 RID: 1591
			QueryNotCanonical = 32UL,
			// Token: 0x04000638 RID: 1592
			FragmentNotCanonical = 64UL,
			// Token: 0x04000639 RID: 1593
			CannotDisplayCanonical = 127UL,
			// Token: 0x0400063A RID: 1594
			E_UserNotCanonical = 128UL,
			// Token: 0x0400063B RID: 1595
			E_HostNotCanonical = 256UL,
			// Token: 0x0400063C RID: 1596
			E_PortNotCanonical = 512UL,
			// Token: 0x0400063D RID: 1597
			E_PathNotCanonical = 1024UL,
			// Token: 0x0400063E RID: 1598
			E_QueryNotCanonical = 2048UL,
			// Token: 0x0400063F RID: 1599
			E_FragmentNotCanonical = 4096UL,
			// Token: 0x04000640 RID: 1600
			E_CannotDisplayCanonical = 8064UL,
			// Token: 0x04000641 RID: 1601
			ShouldBeCompressed = 8192UL,
			// Token: 0x04000642 RID: 1602
			FirstSlashAbsent = 16384UL,
			// Token: 0x04000643 RID: 1603
			BackslashInPath = 32768UL,
			// Token: 0x04000644 RID: 1604
			IndexMask = 65535UL,
			// Token: 0x04000645 RID: 1605
			HostTypeMask = 458752UL,
			// Token: 0x04000646 RID: 1606
			HostNotParsed = 0UL,
			// Token: 0x04000647 RID: 1607
			IPv6HostType = 65536UL,
			// Token: 0x04000648 RID: 1608
			IPv4HostType = 131072UL,
			// Token: 0x04000649 RID: 1609
			DnsHostType = 196608UL,
			// Token: 0x0400064A RID: 1610
			UncHostType = 262144UL,
			// Token: 0x0400064B RID: 1611
			BasicHostType = 327680UL,
			// Token: 0x0400064C RID: 1612
			UnusedHostType = 393216UL,
			// Token: 0x0400064D RID: 1613
			UnknownHostType = 458752UL,
			// Token: 0x0400064E RID: 1614
			UserEscaped = 524288UL,
			// Token: 0x0400064F RID: 1615
			AuthorityFound = 1048576UL,
			// Token: 0x04000650 RID: 1616
			HasUserInfo = 2097152UL,
			// Token: 0x04000651 RID: 1617
			LoopbackHost = 4194304UL,
			// Token: 0x04000652 RID: 1618
			NotDefaultPort = 8388608UL,
			// Token: 0x04000653 RID: 1619
			UserDrivenParsing = 16777216UL,
			// Token: 0x04000654 RID: 1620
			CanonicalDnsHost = 33554432UL,
			// Token: 0x04000655 RID: 1621
			ErrorOrParsingRecursion = 67108864UL,
			// Token: 0x04000656 RID: 1622
			DosPath = 134217728UL,
			// Token: 0x04000657 RID: 1623
			UncPath = 268435456UL,
			// Token: 0x04000658 RID: 1624
			ImplicitFile = 536870912UL,
			// Token: 0x04000659 RID: 1625
			MinimalUriInfoSet = 1073741824UL,
			// Token: 0x0400065A RID: 1626
			AllUriInfoSet = 2147483648UL,
			// Token: 0x0400065B RID: 1627
			IdnHost = 4294967296UL,
			// Token: 0x0400065C RID: 1628
			HasUnicode = 8589934592UL,
			// Token: 0x0400065D RID: 1629
			HostUnicodeNormalized = 17179869184UL,
			// Token: 0x0400065E RID: 1630
			RestUnicodeNormalized = 34359738368UL,
			// Token: 0x0400065F RID: 1631
			UnicodeHost = 68719476736UL,
			// Token: 0x04000660 RID: 1632
			IntranetUri = 137438953472UL,
			// Token: 0x04000661 RID: 1633
			UseOrigUncdStrOffset = 274877906944UL,
			// Token: 0x04000662 RID: 1634
			UserIriCanonical = 549755813888UL,
			// Token: 0x04000663 RID: 1635
			PathIriCanonical = 1099511627776UL,
			// Token: 0x04000664 RID: 1636
			QueryIriCanonical = 2199023255552UL,
			// Token: 0x04000665 RID: 1637
			FragmentIriCanonical = 4398046511104UL,
			// Token: 0x04000666 RID: 1638
			IriCanonical = 8246337208320UL,
			// Token: 0x04000667 RID: 1639
			CompressedSlashes = 17592186044416UL
		}

		// Token: 0x020000BB RID: 187
		public class UriInfo : Object
		{
			// Token: 0x06000830 RID: 2096 RVA: 0x0002BCE8 File Offset: 0x00029EE8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UriInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.UriInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000831 RID: 2097 RVA: 0x0002BD34 File Offset: 0x00029F34
			// Note: this type is marked as 'beforefieldinit'.
			static UriInfo()
			{
				Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Uri>.NativeClassPtr, "UriInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr);
				Uri.UriInfo.NativeFieldInfoPtr_Host = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr, "Host");
				Uri.UriInfo.NativeFieldInfoPtr_ScopeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr, "ScopeId");
				Uri.UriInfo.NativeFieldInfoPtr_String = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr, "String");
				Uri.UriInfo.NativeFieldInfoPtr_Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr, "Offset");
				Uri.UriInfo.NativeFieldInfoPtr_DnsSafeHost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr, "DnsSafeHost");
				Uri.UriInfo.NativeFieldInfoPtr_MoreInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr, "MoreInfo");
				Uri.UriInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri.UriInfo>.NativeClassPtr, 100664329);
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x0000257C File Offset: 0x0000077C
			public UriInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000213 RID: 531
			// (get) Token: 0x06000833 RID: 2099 RVA: 0x0002BDEC File Offset: 0x00029FEC
			// (set) Token: 0x06000834 RID: 2100 RVA: 0x0002BE15 File Offset: 0x0002A015
			public unsafe string Host
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_Host);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_Host), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000214 RID: 532
			// (get) Token: 0x06000835 RID: 2101 RVA: 0x0002BE3C File Offset: 0x0002A03C
			// (set) Token: 0x06000836 RID: 2102 RVA: 0x0002BE65 File Offset: 0x0002A065
			public unsafe string ScopeId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_ScopeId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_ScopeId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000215 RID: 533
			// (get) Token: 0x06000837 RID: 2103 RVA: 0x0002BE8C File Offset: 0x0002A08C
			// (set) Token: 0x06000838 RID: 2104 RVA: 0x0002BEB5 File Offset: 0x0002A0B5
			public unsafe string String
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_String);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_String), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000216 RID: 534
			// (get) Token: 0x06000839 RID: 2105 RVA: 0x0002BEDC File Offset: 0x0002A0DC
			// (set) Token: 0x0600083A RID: 2106 RVA: 0x0002BF04 File Offset: 0x0002A104
			public unsafe Uri.Offset Offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_Offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_Offset)) = value;
				}
			}

			// Token: 0x17000217 RID: 535
			// (get) Token: 0x0600083B RID: 2107 RVA: 0x0002BF28 File Offset: 0x0002A128
			// (set) Token: 0x0600083C RID: 2108 RVA: 0x0002BF51 File Offset: 0x0002A151
			public unsafe string DnsSafeHost
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_DnsSafeHost);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_DnsSafeHost), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000218 RID: 536
			// (get) Token: 0x0600083D RID: 2109 RVA: 0x0002BF78 File Offset: 0x0002A178
			// (set) Token: 0x0600083E RID: 2110 RVA: 0x0002BFAC File Offset: 0x0002A1AC
			public unsafe Uri.MoreInfo MoreInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_MoreInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri.MoreInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.UriInfo.NativeFieldInfoPtr_MoreInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000668 RID: 1640
			private static readonly IntPtr NativeFieldInfoPtr_Host;

			// Token: 0x04000669 RID: 1641
			private static readonly IntPtr NativeFieldInfoPtr_ScopeId;

			// Token: 0x0400066A RID: 1642
			private static readonly IntPtr NativeFieldInfoPtr_String;

			// Token: 0x0400066B RID: 1643
			private static readonly IntPtr NativeFieldInfoPtr_Offset;

			// Token: 0x0400066C RID: 1644
			private static readonly IntPtr NativeFieldInfoPtr_DnsSafeHost;

			// Token: 0x0400066D RID: 1645
			private static readonly IntPtr NativeFieldInfoPtr_MoreInfo;

			// Token: 0x0400066E RID: 1646
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000BC RID: 188
		[StructLayout(2)]
		public struct Offset
		{
			// Token: 0x0600083F RID: 2111 RVA: 0x0002BFD4 File Offset: 0x0002A1D4
			// Note: this type is marked as 'beforefieldinit'.
			static Offset()
			{
				Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Uri>.NativeClassPtr, "Offset");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr);
				Uri.Offset.NativeFieldInfoPtr_Scheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, "Scheme");
				Uri.Offset.NativeFieldInfoPtr_User = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, "User");
				Uri.Offset.NativeFieldInfoPtr_Host = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, "Host");
				Uri.Offset.NativeFieldInfoPtr_PortValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, "PortValue");
				Uri.Offset.NativeFieldInfoPtr_Path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, "Path");
				Uri.Offset.NativeFieldInfoPtr_Query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, "Query");
				Uri.Offset.NativeFieldInfoPtr_Fragment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, "Fragment");
				Uri.Offset.NativeFieldInfoPtr_End = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, "End");
			}

			// Token: 0x06000840 RID: 2112 RVA: 0x0002C09F File Offset: 0x0002A29F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Uri.Offset>.NativeClassPtr, ref this));
			}

			// Token: 0x0400066F RID: 1647
			private static readonly IntPtr NativeFieldInfoPtr_Scheme;

			// Token: 0x04000670 RID: 1648
			private static readonly IntPtr NativeFieldInfoPtr_User;

			// Token: 0x04000671 RID: 1649
			private static readonly IntPtr NativeFieldInfoPtr_Host;

			// Token: 0x04000672 RID: 1650
			private static readonly IntPtr NativeFieldInfoPtr_PortValue;

			// Token: 0x04000673 RID: 1651
			private static readonly IntPtr NativeFieldInfoPtr_Path;

			// Token: 0x04000674 RID: 1652
			private static readonly IntPtr NativeFieldInfoPtr_Query;

			// Token: 0x04000675 RID: 1653
			private static readonly IntPtr NativeFieldInfoPtr_Fragment;

			// Token: 0x04000676 RID: 1654
			private static readonly IntPtr NativeFieldInfoPtr_End;

			// Token: 0x04000677 RID: 1655
			[FieldOffset(0)]
			public ushort Scheme;

			// Token: 0x04000678 RID: 1656
			[FieldOffset(2)]
			public ushort User;

			// Token: 0x04000679 RID: 1657
			[FieldOffset(4)]
			public ushort Host;

			// Token: 0x0400067A RID: 1658
			[FieldOffset(6)]
			public ushort PortValue;

			// Token: 0x0400067B RID: 1659
			[FieldOffset(8)]
			public ushort Path;

			// Token: 0x0400067C RID: 1660
			[FieldOffset(10)]
			public ushort Query;

			// Token: 0x0400067D RID: 1661
			[FieldOffset(12)]
			public ushort Fragment;

			// Token: 0x0400067E RID: 1662
			[FieldOffset(14)]
			public ushort End;
		}

		// Token: 0x020000BD RID: 189
		public class MoreInfo : Object
		{
			// Token: 0x06000841 RID: 2113 RVA: 0x0002C0B4 File Offset: 0x0002A2B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MoreInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Uri.MoreInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000842 RID: 2114 RVA: 0x0002C100 File Offset: 0x0002A300
			// Note: this type is marked as 'beforefieldinit'.
			static MoreInfo()
			{
				Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Uri>.NativeClassPtr, "MoreInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr);
				Uri.MoreInfo.NativeFieldInfoPtr_Path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr, "Path");
				Uri.MoreInfo.NativeFieldInfoPtr_Query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr, "Query");
				Uri.MoreInfo.NativeFieldInfoPtr_Fragment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr, "Fragment");
				Uri.MoreInfo.NativeFieldInfoPtr_AbsoluteUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr, "AbsoluteUri");
				Uri.MoreInfo.NativeFieldInfoPtr_Hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr, "Hash");
				Uri.MoreInfo.NativeFieldInfoPtr_RemoteUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr, "RemoteUrl");
				Uri.MoreInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Uri.MoreInfo>.NativeClassPtr, 100664330);
			}

			// Token: 0x06000843 RID: 2115 RVA: 0x0000257C File Offset: 0x0000077C
			public MoreInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000219 RID: 537
			// (get) Token: 0x06000844 RID: 2116 RVA: 0x0002C1B8 File Offset: 0x0002A3B8
			// (set) Token: 0x06000845 RID: 2117 RVA: 0x0002C1E1 File Offset: 0x0002A3E1
			public unsafe string Path
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_Path);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_Path), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700021A RID: 538
			// (get) Token: 0x06000846 RID: 2118 RVA: 0x0002C208 File Offset: 0x0002A408
			// (set) Token: 0x06000847 RID: 2119 RVA: 0x0002C231 File Offset: 0x0002A431
			public unsafe string Query
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_Query);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_Query), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700021B RID: 539
			// (get) Token: 0x06000848 RID: 2120 RVA: 0x0002C258 File Offset: 0x0002A458
			// (set) Token: 0x06000849 RID: 2121 RVA: 0x0002C281 File Offset: 0x0002A481
			public unsafe string Fragment
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_Fragment);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_Fragment), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700021C RID: 540
			// (get) Token: 0x0600084A RID: 2122 RVA: 0x0002C2A8 File Offset: 0x0002A4A8
			// (set) Token: 0x0600084B RID: 2123 RVA: 0x0002C2D1 File Offset: 0x0002A4D1
			public unsafe string AbsoluteUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_AbsoluteUri);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_AbsoluteUri), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700021D RID: 541
			// (get) Token: 0x0600084C RID: 2124 RVA: 0x0002C2F8 File Offset: 0x0002A4F8
			// (set) Token: 0x0600084D RID: 2125 RVA: 0x0002C320 File Offset: 0x0002A520
			public unsafe int Hash
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_Hash);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_Hash)) = value;
				}
			}

			// Token: 0x1700021E RID: 542
			// (get) Token: 0x0600084E RID: 2126 RVA: 0x0002C344 File Offset: 0x0002A544
			// (set) Token: 0x0600084F RID: 2127 RVA: 0x0002C36D File Offset: 0x0002A56D
			public unsafe string RemoteUrl
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_RemoteUrl);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Uri.MoreInfo.NativeFieldInfoPtr_RemoteUrl), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400067F RID: 1663
			private static readonly IntPtr NativeFieldInfoPtr_Path;

			// Token: 0x04000680 RID: 1664
			private static readonly IntPtr NativeFieldInfoPtr_Query;

			// Token: 0x04000681 RID: 1665
			private static readonly IntPtr NativeFieldInfoPtr_Fragment;

			// Token: 0x04000682 RID: 1666
			private static readonly IntPtr NativeFieldInfoPtr_AbsoluteUri;

			// Token: 0x04000683 RID: 1667
			private static readonly IntPtr NativeFieldInfoPtr_Hash;

			// Token: 0x04000684 RID: 1668
			private static readonly IntPtr NativeFieldInfoPtr_RemoteUrl;

			// Token: 0x04000685 RID: 1669
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000BE RID: 190
		[Flags]
		public enum Check
		{
			// Token: 0x04000687 RID: 1671
			None = 0,
			// Token: 0x04000688 RID: 1672
			EscapedCanonical = 1,
			// Token: 0x04000689 RID: 1673
			DisplayCanonical = 2,
			// Token: 0x0400068A RID: 1674
			DotSlashAttn = 4,
			// Token: 0x0400068B RID: 1675
			DotSlashEscaped = 128,
			// Token: 0x0400068C RID: 1676
			BackslashInPath = 16,
			// Token: 0x0400068D RID: 1677
			ReservedFound = 32,
			// Token: 0x0400068E RID: 1678
			NotIriCanonical = 64,
			// Token: 0x0400068F RID: 1679
			FoundNonAscii = 8
		}
	}
}
