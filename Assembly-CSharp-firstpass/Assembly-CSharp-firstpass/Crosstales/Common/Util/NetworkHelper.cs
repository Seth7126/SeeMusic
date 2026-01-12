using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Crosstales.Common.Util
{
	// Token: 0x0200008F RID: 143
	public class NetworkHelper : Object
	{
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0002FB60 File Offset: 0x0002DD60
		public unsafe static bool isInternetAvailable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039125, XrefRangeEnd = 1039126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_get_isInternetAvailable_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0002FBA4 File Offset: 0x0002DDA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039126, XrefRangeEnd = 1039134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool OpenURL(string url)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_OpenURL_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0002FBFC File Offset: 0x0002DDFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039134, XrefRangeEnd = 1039182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RemoteCertificateValidationCallback(Object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(certificate);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sslPolicyErrors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_RemoteCertificateValidationCallback_Public_Static_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0002FC98 File Offset: 0x0002DE98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1039186, RefRangeEnd = 1039187, XrefRangeStart = 1039182, XrefRangeEnd = 1039186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetURLFromFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_GetURLFromFile_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0002FCEC File Offset: 0x0002DEEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1039215, RefRangeEnd = 1039217, XrefRangeStart = 1039187, XrefRangeEnd = 1039215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ValidateURL(string url, bool removeProtocol = false, bool removeWWW = true, bool removeSlash = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeProtocol;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeWWW;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeSlash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_ValidateURL_Public_Static_String_String_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0002FD78 File Offset: 0x0002DF78
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1039221, RefRangeEnd = 1039229, XrefRangeStart = 1039217, XrefRangeEnd = 1039221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isURL(string url)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_isURL_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0002FDD0 File Offset: 0x0002DFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039229, XrefRangeEnd = 1039252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isIPv4(string ip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_isIPv4_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002FE28 File Offset: 0x0002E028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039252, XrefRangeEnd = 1039273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetIP(string host)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_GetIP_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0002FE7C File Offset: 0x0002E07C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039273, XrefRangeEnd = 1039274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ValidURLFromFilePath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_ValidURLFromFilePath_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0002FED0 File Offset: 0x0002E0D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039274, XrefRangeEnd = 1039275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CleanUrl(string url, bool removeProtocol = true, bool removeWWW = true, bool removeSlash = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeProtocol;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeWWW;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeSlash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_CleanUrl_Public_Static_String_String_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0002FF5C File Offset: 0x0002E15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isValidURL(string url)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_isValidURL_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0002FFB4 File Offset: 0x0002E1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039275, XrefRangeEnd = 1039276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void openURL(string url)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr_openURL_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00030000 File Offset: 0x0002E200
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NetworkHelper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0003004C File Offset: 0x0002E24C
		// Note: this type is marked as 'beforefieldinit'.
		static NetworkHelper()
		{
			Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "NetworkHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr);
			NetworkHelper.NativeFieldInfoPtr_FILE_PREFIX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, "FILE_PREFIX");
			NetworkHelper.NativeMethodInfoPtr_get_isInternetAvailable_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664368);
			NetworkHelper.NativeMethodInfoPtr_OpenURL_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664369);
			NetworkHelper.NativeMethodInfoPtr_RemoteCertificateValidationCallback_Public_Static_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664370);
			NetworkHelper.NativeMethodInfoPtr_GetURLFromFile_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664371);
			NetworkHelper.NativeMethodInfoPtr_ValidateURL_Public_Static_String_String_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664372);
			NetworkHelper.NativeMethodInfoPtr_isURL_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664373);
			NetworkHelper.NativeMethodInfoPtr_isIPv4_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664374);
			NetworkHelper.NativeMethodInfoPtr_GetIP_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664375);
			NetworkHelper.NativeMethodInfoPtr_ValidURLFromFilePath_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664376);
			NetworkHelper.NativeMethodInfoPtr_CleanUrl_Public_Static_String_String_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664377);
			NetworkHelper.NativeMethodInfoPtr_isValidURL_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664378);
			NetworkHelper.NativeMethodInfoPtr_openURL_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664379);
			NetworkHelper.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, 100664380);
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x000027A0 File Offset: 0x000009A0
		public NetworkHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00030194 File Offset: 0x0002E394
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x000301B4 File Offset: 0x0002E3B4
		public unsafe static string FILE_PREFIX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NetworkHelper.NativeFieldInfoPtr_FILE_PREFIX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NetworkHelper.NativeFieldInfoPtr_FILE_PREFIX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000720 RID: 1824
		private static readonly IntPtr NativeFieldInfoPtr_FILE_PREFIX;

		// Token: 0x04000721 RID: 1825
		private static readonly IntPtr NativeMethodInfoPtr_get_isInternetAvailable_Public_Static_get_Boolean_0;

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeMethodInfoPtr_OpenURL_Public_Static_Boolean_String_0;

		// Token: 0x04000723 RID: 1827
		private static readonly IntPtr NativeMethodInfoPtr_RemoteCertificateValidationCallback_Public_Static_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0;

		// Token: 0x04000724 RID: 1828
		private static readonly IntPtr NativeMethodInfoPtr_GetURLFromFile_Public_Static_String_String_0;

		// Token: 0x04000725 RID: 1829
		private static readonly IntPtr NativeMethodInfoPtr_ValidateURL_Public_Static_String_String_Boolean_Boolean_Boolean_0;

		// Token: 0x04000726 RID: 1830
		private static readonly IntPtr NativeMethodInfoPtr_isURL_Public_Static_Boolean_String_0;

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeMethodInfoPtr_isIPv4_Public_Static_Boolean_String_0;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeMethodInfoPtr_GetIP_Public_Static_String_String_0;

		// Token: 0x04000729 RID: 1833
		private static readonly IntPtr NativeMethodInfoPtr_ValidURLFromFilePath_Public_Static_String_String_0;

		// Token: 0x0400072A RID: 1834
		private static readonly IntPtr NativeMethodInfoPtr_CleanUrl_Public_Static_String_String_Boolean_Boolean_Boolean_0;

		// Token: 0x0400072B RID: 1835
		private static readonly IntPtr NativeMethodInfoPtr_isValidURL_Public_Static_Boolean_String_0;

		// Token: 0x0400072C RID: 1836
		private static readonly IntPtr NativeMethodInfoPtr_openURL_Private_Static_Void_String_0;

		// Token: 0x0400072D RID: 1837
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000090 RID: 144
		[ObfuscatedName("Crosstales.Common.Util.NetworkHelper/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique : Object
		{
			// Token: 0x06000A2D RID: 2605 RVA: 0x000301CC File Offset: 0x0002E3CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A2E RID: 2606 RVA: 0x00030218 File Offset: 0x0002E418
			[CallerCount(0)]
			public unsafe bool _RemoteCertificateValidationCallback_b__4_0(X509ChainStatus t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(t));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeMethodInfoPtr__RemoteCertificateValidationCallback_b__4_0_Internal_Boolean_X509ChainStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A2F RID: 2607 RVA: 0x00030284 File Offset: 0x0002E484
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique()
			{
				Il2CppClassPointerStore<NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NetworkHelper>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique>.NativeClassPtr);
				NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique>.NativeClassPtr, "<>9");
				NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique>.NativeClassPtr, "<>9__4_0");
				NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique>.NativeClassPtr, 100664382);
				NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeMethodInfoPtr__RemoteCertificateValidationCallback_b__4_0_Internal_Boolean_X509ChainStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique>.NativeClassPtr, 100664383);
			}

			// Token: 0x06000A30 RID: 2608 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700035F RID: 863
			// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00030300 File Offset: 0x0002E500
			// (set) Token: 0x06000A32 RID: 2610 RVA: 0x0003032B File Offset: 0x0002E52B
			public unsafe static NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00030340 File Offset: 0x0002E540
			// (set) Token: 0x06000A34 RID: 2612 RVA: 0x0003036B File Offset: 0x0002E56B
			public unsafe static Func<X509ChainStatus, bool> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<X509ChainStatus, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(NetworkHelper.ObjectCompilerGeneratedNPrivateSealedObFu2X5BoUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400072E RID: 1838
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400072F RID: 1839
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04000730 RID: 1840
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000731 RID: 1841
			private static readonly IntPtr NativeMethodInfoPtr__RemoteCertificateValidationCallback_b__4_0_Internal_Boolean_X509ChainStatus_0;
		}
	}
}
