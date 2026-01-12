using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x02000190 RID: 400
	public class CredentialCache : Object
	{
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001795 RID: 6037 RVA: 0x00079E28 File Offset: 0x00078028
		public unsafe static ICredentials DefaultCredentials
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591764, XrefRangeEnd = 591768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CredentialCache.NativeMethodInfoPtr_get_DefaultCredentials_Public_Static_get_ICredentials_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr3) : null;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001796 RID: 6038 RVA: 0x00079E70 File Offset: 0x00078070
		public unsafe static NetworkCredential DefaultNetworkCredentials
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591768, XrefRangeEnd = 591772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CredentialCache.NativeMethodInfoPtr_get_DefaultNetworkCredentials_Public_Static_get_NetworkCredential_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NetworkCredential>(intPtr3) : null;
			}
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x00079EB8 File Offset: 0x000780B8
		// Note: this type is marked as 'beforefieldinit'.
		static CredentialCache()
		{
			Il2CppClassPointerStore<CredentialCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "CredentialCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CredentialCache>.NativeClassPtr);
			CredentialCache.NativeMethodInfoPtr_get_DefaultCredentials_Public_Static_get_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CredentialCache>.NativeClassPtr, 100666347);
			CredentialCache.NativeMethodInfoPtr_get_DefaultNetworkCredentials_Public_Static_get_NetworkCredential_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CredentialCache>.NativeClassPtr, 100666348);
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x0000257C File Offset: 0x0000077C
		public CredentialCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001356 RID: 4950
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultCredentials_Public_Static_get_ICredentials_0;

		// Token: 0x04001357 RID: 4951
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultNetworkCredentials_Public_Static_get_NetworkCredential_0;
	}
}
