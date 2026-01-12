using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.X509;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200015D RID: 349
	public class X509ChainImplMono : X509ChainImpl
	{
		// Token: 0x060013F1 RID: 5105 RVA: 0x00067824 File Offset: 0x00065A24
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 586898, RefRangeEnd = 586903, XrefRangeStart = 586863, XrefRangeEnd = 586898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509ChainImplMono(bool useMachineContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref useMachineContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x00067884 File Offset: 0x00065A84
		public unsafe override bool IsValid
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509ChainImplMono.NativeMethodInfoPtr_get_IsValid_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x000678E0 File Offset: 0x00065AE0
		public unsafe override X509ChainElementCollection ChainElements
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509ChainImplMono.NativeMethodInfoPtr_get_ChainElements_Public_Virtual_get_X509ChainElementCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509ChainElementCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x00067944 File Offset: 0x00065B44
		public unsafe override X509ChainPolicy ChainPolicy
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509ChainImplMono.NativeMethodInfoPtr_get_ChainPolicy_Public_Virtual_get_X509ChainPolicy_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509ChainPolicy>(intPtr3) : null;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x000679A8 File Offset: 0x00065BA8
		public unsafe override Il2CppReferenceArray<X509ChainStatus> ChainStatus
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586903, XrefRangeEnd = 586907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509ChainImplMono.NativeMethodInfoPtr_get_ChainStatus_Public_Virtual_get_Il2CppReferenceArray_1_X509ChainStatus_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<X509ChainStatus>>(intPtr3) : null;
			}
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x00067A0C File Offset: 0x00065C0C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddStatus(X509ChainStatusFlags error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509ChainImplMono.NativeMethodInfoPtr_AddStatus_Public_Virtual_Void_X509ChainStatusFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x00067A6C File Offset: 0x00065C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586907, XrefRangeEnd = 586953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Build(X509Certificate2 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509ChainImplMono.NativeMethodInfoPtr_Build_Public_Virtual_Boolean_X509Certificate2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x00067AE0 File Offset: 0x00065CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586953, XrefRangeEnd = 586972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), X509ChainImplMono.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x00067B30 File Offset: 0x00065D30
		public unsafe X509Certificate2Collection Roots
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 586981, RefRangeEnd = 586983, XrefRangeStart = 586972, XrefRangeEnd = 586981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_get_Roots_Private_get_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr3) : null;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x00067B88 File Offset: 0x00065D88
		public unsafe X509Certificate2Collection CertificateAuthorities
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 586992, RefRangeEnd = 586993, XrefRangeStart = 586983, XrefRangeEnd = 586992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_get_CertificateAuthorities_Private_get_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr3) : null;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x00067BE0 File Offset: 0x00065DE0
		public unsafe X509Store LMRootStore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 587000, RefRangeEnd = 587002, XrefRangeStart = 586993, XrefRangeEnd = 587000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_get_LMRootStore_Private_get_X509Store_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr3) : null;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x00067C38 File Offset: 0x00065E38
		public unsafe X509Store UserRootStore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 587009, RefRangeEnd = 587011, XrefRangeStart = 587002, XrefRangeEnd = 587009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_get_UserRootStore_Private_get_X509Store_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr3) : null;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060013FD RID: 5117 RVA: 0x00067C90 File Offset: 0x00065E90
		public unsafe X509Store LMCAStore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 587018, RefRangeEnd = 587020, XrefRangeStart = 587011, XrefRangeEnd = 587018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_get_LMCAStore_Private_get_X509Store_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr3) : null;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x00067CE8 File Offset: 0x00065EE8
		public unsafe X509Store UserCAStore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 587027, RefRangeEnd = 587029, XrefRangeStart = 587020, XrefRangeEnd = 587027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_get_UserCAStore_Private_get_X509Store_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr3) : null;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x00067D40 File Offset: 0x00065F40
		public unsafe X509Certificate2Collection CertificateCollection
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 587037, RefRangeEnd = 587039, XrefRangeStart = 587029, XrefRangeEnd = 587037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_get_CertificateCollection_Private_get_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr3) : null;
			}
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x00067D98 File Offset: 0x00065F98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587058, RefRangeEnd = 587059, XrefRangeStart = 587039, XrefRangeEnd = 587058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509ChainStatusFlags BuildChainFrom(X509Certificate2 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_BuildChainFrom_Private_X509ChainStatusFlags_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x00067E00 File Offset: 0x00066000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587064, RefRangeEnd = 587065, XrefRangeStart = 587059, XrefRangeEnd = 587064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2 SelectBestFromCollection(X509Certificate2 child, X509Certificate2Collection c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_SelectBestFromCollection_Private_X509Certificate2_X509Certificate2_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2>(intPtr3) : null;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x00067E88 File Offset: 0x00066088
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587075, RefRangeEnd = 587076, XrefRangeStart = 587065, XrefRangeEnd = 587075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2 FindParent(X509Certificate2 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_FindParent_Private_X509Certificate2_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2>(intPtr3) : null;
			}
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x00067EF8 File Offset: 0x000660F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587076, XrefRangeEnd = 587088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsChainComplete(X509Certificate2 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_IsChainComplete_Private_Boolean_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00067F60 File Offset: 0x00066160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587088, XrefRangeEnd = 587092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSelfIssued(X509Certificate2 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_IsSelfIssued_Private_Boolean_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x00067FC8 File Offset: 0x000661C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587111, RefRangeEnd = 587112, XrefRangeStart = 587092, XrefRangeEnd = 587111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateChain(X509ChainStatusFlags flag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_ValidateChain_Private_Void_X509ChainStatusFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0006801C File Offset: 0x0006621C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 587141, RefRangeEnd = 587144, XrefRangeStart = 587112, XrefRangeEnd = 587141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Process(int n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_Process_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x00068070 File Offset: 0x00066270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587176, RefRangeEnd = 587177, XrefRangeStart = 587144, XrefRangeEnd = 587176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareForNextCertificate(int n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_PrepareForNextCertificate_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x000680C4 File Offset: 0x000662C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587177, XrefRangeEnd = 587184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WrapUp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_WrapUp_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x00068108 File Offset: 0x00066308
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 587205, RefRangeEnd = 587208, XrefRangeStart = 587184, XrefRangeEnd = 587205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessCertificateExtensions(X509ChainElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_ProcessCertificateExtensions_Private_Void_X509ChainElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x00068164 File Offset: 0x00066364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587208, XrefRangeEnd = 587210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSignedWith(X509Certificate2 signed, AsymmetricAlgorithm pubkey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(signed);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pubkey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_IsSignedWith_Private_Boolean_X509Certificate2_AsymmetricAlgorithm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x000681E4 File Offset: 0x000663E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 587219, RefRangeEnd = 587222, XrefRangeStart = 587210, XrefRangeEnd = 587219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetSubjectKeyIdentifier(X509Certificate2 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_GetSubjectKeyIdentifier_Private_String_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x00068248 File Offset: 0x00066448
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 587231, RefRangeEnd = 587234, XrefRangeStart = 587222, XrefRangeEnd = 587231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAuthorityKeyIdentifier(X509Certificate2 certificate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Certificate2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0006829C File Offset: 0x0006649C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587234, XrefRangeEnd = 587242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAuthorityKeyIdentifier(X509Crl crl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(crl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Crl_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x000682F0 File Offset: 0x000664F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 587257, RefRangeEnd = 587260, XrefRangeStart = 587242, XrefRangeEnd = 587257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAuthorityKeyIdentifier(X509Extension ext)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Extension_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x00068344 File Offset: 0x00066544
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587268, RefRangeEnd = 587269, XrefRangeStart = 587260, XrefRangeEnd = 587268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckRevocationOnChain(X509ChainStatusFlags flag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_CheckRevocationOnChain_Private_Void_X509ChainStatusFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x00068398 File Offset: 0x00066598
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587277, RefRangeEnd = 587278, XrefRangeStart = 587269, XrefRangeEnd = 587277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509ChainStatusFlags CheckRevocation(X509Certificate2 certificate, int ca, bool online)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ca;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref online;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_CheckRevocation_Private_X509ChainStatusFlags_X509Certificate2_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x00068428 File Offset: 0x00066628
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 587296, RefRangeEnd = 587298, XrefRangeStart = 587278, XrefRangeEnd = 587296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509ChainStatusFlags CheckRevocation(X509Certificate2 certificate, X509Certificate2 ca_cert, bool online)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ca_cert);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref online;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_CheckRevocation_Private_X509ChainStatusFlags_X509Certificate2_X509Certificate2_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x000684BC File Offset: 0x000666BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 587333, RefRangeEnd = 587337, XrefRangeStart = 587298, XrefRangeEnd = 587333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509Crl CheckCrls(string subject, string ski, X509Store store)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ski);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(store);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_CheckCrls_Private_Static_X509Crl_String_String_X509Store_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Crl>(intPtr3) : null;
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0006854C File Offset: 0x0006674C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587357, RefRangeEnd = 587358, XrefRangeStart = 587337, XrefRangeEnd = 587357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Crl FindCrl(X509Certificate2 caCertificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(caCertificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_FindCrl_Private_X509Crl_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Crl>(intPtr3) : null;
			}
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x000685BC File Offset: 0x000667BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587358, XrefRangeEnd = 587377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ProcessCrlExtensions(X509Crl crl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(crl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_ProcessCrlExtensions_Private_Boolean_X509Crl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x00068624 File Offset: 0x00066824
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 587393, RefRangeEnd = 587394, XrefRangeStart = 587377, XrefRangeEnd = 587393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ProcessCrlEntryExtensions(X509Crl.X509CrlEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainImplMono.NativeMethodInfoPtr_ProcessCrlEntryExtensions_Private_Boolean_X509CrlEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0006868C File Offset: 0x0006688C
		// Note: this type is marked as 'beforefieldinit'.
		static X509ChainImplMono()
		{
			Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509ChainImplMono");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr);
			X509ChainImplMono.NativeFieldInfoPtr_location = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "location");
			X509ChainImplMono.NativeFieldInfoPtr_elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "elements");
			X509ChainImplMono.NativeFieldInfoPtr_policy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "policy");
			X509ChainImplMono.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "status");
			X509ChainImplMono.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "Empty");
			X509ChainImplMono.NativeFieldInfoPtr_max_path_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "max_path_length");
			X509ChainImplMono.NativeFieldInfoPtr_working_issuer_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "working_issuer_name");
			X509ChainImplMono.NativeFieldInfoPtr_working_public_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "working_public_key");
			X509ChainImplMono.NativeFieldInfoPtr_bce_restriction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "bce_restriction");
			X509ChainImplMono.NativeFieldInfoPtr_roots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "roots");
			X509ChainImplMono.NativeFieldInfoPtr_cas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "cas");
			X509ChainImplMono.NativeFieldInfoPtr_root_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "root_store");
			X509ChainImplMono.NativeFieldInfoPtr_ca_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "ca_store");
			X509ChainImplMono.NativeFieldInfoPtr_user_root_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "user_root_store");
			X509ChainImplMono.NativeFieldInfoPtr_user_ca_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "user_ca_store");
			X509ChainImplMono.NativeFieldInfoPtr_collection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, "collection");
			X509ChainImplMono.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665903);
			X509ChainImplMono.NativeMethodInfoPtr_get_IsValid_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665904);
			X509ChainImplMono.NativeMethodInfoPtr_get_ChainElements_Public_Virtual_get_X509ChainElementCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665905);
			X509ChainImplMono.NativeMethodInfoPtr_get_ChainPolicy_Public_Virtual_get_X509ChainPolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665906);
			X509ChainImplMono.NativeMethodInfoPtr_get_ChainStatus_Public_Virtual_get_Il2CppReferenceArray_1_X509ChainStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665907);
			X509ChainImplMono.NativeMethodInfoPtr_AddStatus_Public_Virtual_Void_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665908);
			X509ChainImplMono.NativeMethodInfoPtr_Build_Public_Virtual_Boolean_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665909);
			X509ChainImplMono.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665910);
			X509ChainImplMono.NativeMethodInfoPtr_get_Roots_Private_get_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665911);
			X509ChainImplMono.NativeMethodInfoPtr_get_CertificateAuthorities_Private_get_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665912);
			X509ChainImplMono.NativeMethodInfoPtr_get_LMRootStore_Private_get_X509Store_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665913);
			X509ChainImplMono.NativeMethodInfoPtr_get_UserRootStore_Private_get_X509Store_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665914);
			X509ChainImplMono.NativeMethodInfoPtr_get_LMCAStore_Private_get_X509Store_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665915);
			X509ChainImplMono.NativeMethodInfoPtr_get_UserCAStore_Private_get_X509Store_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665916);
			X509ChainImplMono.NativeMethodInfoPtr_get_CertificateCollection_Private_get_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665917);
			X509ChainImplMono.NativeMethodInfoPtr_BuildChainFrom_Private_X509ChainStatusFlags_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665918);
			X509ChainImplMono.NativeMethodInfoPtr_SelectBestFromCollection_Private_X509Certificate2_X509Certificate2_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665919);
			X509ChainImplMono.NativeMethodInfoPtr_FindParent_Private_X509Certificate2_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665920);
			X509ChainImplMono.NativeMethodInfoPtr_IsChainComplete_Private_Boolean_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665921);
			X509ChainImplMono.NativeMethodInfoPtr_IsSelfIssued_Private_Boolean_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665922);
			X509ChainImplMono.NativeMethodInfoPtr_ValidateChain_Private_Void_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665923);
			X509ChainImplMono.NativeMethodInfoPtr_Process_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665924);
			X509ChainImplMono.NativeMethodInfoPtr_PrepareForNextCertificate_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665925);
			X509ChainImplMono.NativeMethodInfoPtr_WrapUp_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665926);
			X509ChainImplMono.NativeMethodInfoPtr_ProcessCertificateExtensions_Private_Void_X509ChainElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665927);
			X509ChainImplMono.NativeMethodInfoPtr_IsSignedWith_Private_Boolean_X509Certificate2_AsymmetricAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665928);
			X509ChainImplMono.NativeMethodInfoPtr_GetSubjectKeyIdentifier_Private_String_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665929);
			X509ChainImplMono.NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665930);
			X509ChainImplMono.NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Crl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665931);
			X509ChainImplMono.NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Extension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665932);
			X509ChainImplMono.NativeMethodInfoPtr_CheckRevocationOnChain_Private_Void_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665933);
			X509ChainImplMono.NativeMethodInfoPtr_CheckRevocation_Private_X509ChainStatusFlags_X509Certificate2_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665934);
			X509ChainImplMono.NativeMethodInfoPtr_CheckRevocation_Private_X509ChainStatusFlags_X509Certificate2_X509Certificate2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665935);
			X509ChainImplMono.NativeMethodInfoPtr_CheckCrls_Private_Static_X509Crl_String_String_X509Store_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665936);
			X509ChainImplMono.NativeMethodInfoPtr_FindCrl_Private_X509Crl_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665937);
			X509ChainImplMono.NativeMethodInfoPtr_ProcessCrlExtensions_Private_Boolean_X509Crl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665938);
			X509ChainImplMono.NativeMethodInfoPtr_ProcessCrlEntryExtensions_Private_Boolean_X509CrlEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainImplMono>.NativeClassPtr, 100665939);
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x00009E34 File Offset: 0x00008034
		public X509ChainImplMono(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x00068AE0 File Offset: 0x00066CE0
		// (set) Token: 0x06001419 RID: 5145 RVA: 0x00068B08 File Offset: 0x00066D08
		public unsafe StoreLocation location
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_location);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_location)) = value;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x00068B2C File Offset: 0x00066D2C
		// (set) Token: 0x0600141B RID: 5147 RVA: 0x00068B60 File Offset: 0x00066D60
		public unsafe X509ChainElementCollection elements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_elements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509ChainElementCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_elements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x00068B88 File Offset: 0x00066D88
		// (set) Token: 0x0600141D RID: 5149 RVA: 0x00068BBC File Offset: 0x00066DBC
		public unsafe X509ChainPolicy policy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_policy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509ChainPolicy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_policy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x00068BE4 File Offset: 0x00066DE4
		// (set) Token: 0x0600141F RID: 5151 RVA: 0x00068C18 File Offset: 0x00066E18
		public unsafe Il2CppReferenceArray<X509ChainStatus> status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_status);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<X509ChainStatus>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_status), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x00068C40 File Offset: 0x00066E40
		// (set) Token: 0x06001421 RID: 5153 RVA: 0x00068C6B File Offset: 0x00066E6B
		public unsafe static Il2CppReferenceArray<X509ChainStatus> Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509ChainImplMono.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<X509ChainStatus>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509ChainImplMono.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001422 RID: 5154 RVA: 0x00068C80 File Offset: 0x00066E80
		// (set) Token: 0x06001423 RID: 5155 RVA: 0x00068CA8 File Offset: 0x00066EA8
		public unsafe int max_path_length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_max_path_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_max_path_length)) = value;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x00068CCC File Offset: 0x00066ECC
		// (set) Token: 0x06001425 RID: 5157 RVA: 0x00068D00 File Offset: 0x00066F00
		public unsafe X500DistinguishedName working_issuer_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_working_issuer_name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X500DistinguishedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_working_issuer_name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001426 RID: 5158 RVA: 0x00068D28 File Offset: 0x00066F28
		// (set) Token: 0x06001427 RID: 5159 RVA: 0x00068D5C File Offset: 0x00066F5C
		public unsafe AsymmetricAlgorithm working_public_key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_working_public_key);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithm>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_working_public_key), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x00068D84 File Offset: 0x00066F84
		// (set) Token: 0x06001429 RID: 5161 RVA: 0x00068DB8 File Offset: 0x00066FB8
		public unsafe X509ChainElement bce_restriction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_bce_restriction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509ChainElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_bce_restriction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x00068DE0 File Offset: 0x00066FE0
		// (set) Token: 0x0600142B RID: 5163 RVA: 0x00068E14 File Offset: 0x00067014
		public unsafe X509Certificate2Collection roots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_roots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_roots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x0600142C RID: 5164 RVA: 0x00068E3C File Offset: 0x0006703C
		// (set) Token: 0x0600142D RID: 5165 RVA: 0x00068E70 File Offset: 0x00067070
		public unsafe X509Certificate2Collection cas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_cas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_cas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x00068E98 File Offset: 0x00067098
		// (set) Token: 0x0600142F RID: 5167 RVA: 0x00068ECC File Offset: 0x000670CC
		public unsafe X509Store root_store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_root_store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_root_store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x00068EF4 File Offset: 0x000670F4
		// (set) Token: 0x06001431 RID: 5169 RVA: 0x00068F28 File Offset: 0x00067128
		public unsafe X509Store ca_store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_ca_store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_ca_store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x00068F50 File Offset: 0x00067150
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x00068F84 File Offset: 0x00067184
		public unsafe X509Store user_root_store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_user_root_store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_user_root_store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x00068FAC File Offset: 0x000671AC
		// (set) Token: 0x06001435 RID: 5173 RVA: 0x00068FE0 File Offset: 0x000671E0
		public unsafe X509Store user_ca_store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_user_ca_store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_user_ca_store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x00069008 File Offset: 0x00067208
		// (set) Token: 0x06001437 RID: 5175 RVA: 0x0006903C File Offset: 0x0006723C
		public unsafe X509Certificate2Collection collection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_collection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainImplMono.NativeFieldInfoPtr_collection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001052 RID: 4178
		private static readonly IntPtr NativeFieldInfoPtr_location;

		// Token: 0x04001053 RID: 4179
		private static readonly IntPtr NativeFieldInfoPtr_elements;

		// Token: 0x04001054 RID: 4180
		private static readonly IntPtr NativeFieldInfoPtr_policy;

		// Token: 0x04001055 RID: 4181
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x04001056 RID: 4182
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04001057 RID: 4183
		private static readonly IntPtr NativeFieldInfoPtr_max_path_length;

		// Token: 0x04001058 RID: 4184
		private static readonly IntPtr NativeFieldInfoPtr_working_issuer_name;

		// Token: 0x04001059 RID: 4185
		private static readonly IntPtr NativeFieldInfoPtr_working_public_key;

		// Token: 0x0400105A RID: 4186
		private static readonly IntPtr NativeFieldInfoPtr_bce_restriction;

		// Token: 0x0400105B RID: 4187
		private static readonly IntPtr NativeFieldInfoPtr_roots;

		// Token: 0x0400105C RID: 4188
		private static readonly IntPtr NativeFieldInfoPtr_cas;

		// Token: 0x0400105D RID: 4189
		private static readonly IntPtr NativeFieldInfoPtr_root_store;

		// Token: 0x0400105E RID: 4190
		private static readonly IntPtr NativeFieldInfoPtr_ca_store;

		// Token: 0x0400105F RID: 4191
		private static readonly IntPtr NativeFieldInfoPtr_user_root_store;

		// Token: 0x04001060 RID: 4192
		private static readonly IntPtr NativeFieldInfoPtr_user_ca_store;

		// Token: 0x04001061 RID: 4193
		private static readonly IntPtr NativeFieldInfoPtr_collection;

		// Token: 0x04001062 RID: 4194
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04001063 RID: 4195
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValid_Public_Virtual_get_Boolean_0;

		// Token: 0x04001064 RID: 4196
		private static readonly IntPtr NativeMethodInfoPtr_get_ChainElements_Public_Virtual_get_X509ChainElementCollection_0;

		// Token: 0x04001065 RID: 4197
		private static readonly IntPtr NativeMethodInfoPtr_get_ChainPolicy_Public_Virtual_get_X509ChainPolicy_0;

		// Token: 0x04001066 RID: 4198
		private static readonly IntPtr NativeMethodInfoPtr_get_ChainStatus_Public_Virtual_get_Il2CppReferenceArray_1_X509ChainStatus_0;

		// Token: 0x04001067 RID: 4199
		private static readonly IntPtr NativeMethodInfoPtr_AddStatus_Public_Virtual_Void_X509ChainStatusFlags_0;

		// Token: 0x04001068 RID: 4200
		private static readonly IntPtr NativeMethodInfoPtr_Build_Public_Virtual_Boolean_X509Certificate2_0;

		// Token: 0x04001069 RID: 4201
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

		// Token: 0x0400106A RID: 4202
		private static readonly IntPtr NativeMethodInfoPtr_get_Roots_Private_get_X509Certificate2Collection_0;

		// Token: 0x0400106B RID: 4203
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateAuthorities_Private_get_X509Certificate2Collection_0;

		// Token: 0x0400106C RID: 4204
		private static readonly IntPtr NativeMethodInfoPtr_get_LMRootStore_Private_get_X509Store_0;

		// Token: 0x0400106D RID: 4205
		private static readonly IntPtr NativeMethodInfoPtr_get_UserRootStore_Private_get_X509Store_0;

		// Token: 0x0400106E RID: 4206
		private static readonly IntPtr NativeMethodInfoPtr_get_LMCAStore_Private_get_X509Store_0;

		// Token: 0x0400106F RID: 4207
		private static readonly IntPtr NativeMethodInfoPtr_get_UserCAStore_Private_get_X509Store_0;

		// Token: 0x04001070 RID: 4208
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateCollection_Private_get_X509Certificate2Collection_0;

		// Token: 0x04001071 RID: 4209
		private static readonly IntPtr NativeMethodInfoPtr_BuildChainFrom_Private_X509ChainStatusFlags_X509Certificate2_0;

		// Token: 0x04001072 RID: 4210
		private static readonly IntPtr NativeMethodInfoPtr_SelectBestFromCollection_Private_X509Certificate2_X509Certificate2_X509Certificate2Collection_0;

		// Token: 0x04001073 RID: 4211
		private static readonly IntPtr NativeMethodInfoPtr_FindParent_Private_X509Certificate2_X509Certificate2_0;

		// Token: 0x04001074 RID: 4212
		private static readonly IntPtr NativeMethodInfoPtr_IsChainComplete_Private_Boolean_X509Certificate2_0;

		// Token: 0x04001075 RID: 4213
		private static readonly IntPtr NativeMethodInfoPtr_IsSelfIssued_Private_Boolean_X509Certificate2_0;

		// Token: 0x04001076 RID: 4214
		private static readonly IntPtr NativeMethodInfoPtr_ValidateChain_Private_Void_X509ChainStatusFlags_0;

		// Token: 0x04001077 RID: 4215
		private static readonly IntPtr NativeMethodInfoPtr_Process_Private_Void_Int32_0;

		// Token: 0x04001078 RID: 4216
		private static readonly IntPtr NativeMethodInfoPtr_PrepareForNextCertificate_Private_Void_Int32_0;

		// Token: 0x04001079 RID: 4217
		private static readonly IntPtr NativeMethodInfoPtr_WrapUp_Private_Void_0;

		// Token: 0x0400107A RID: 4218
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCertificateExtensions_Private_Void_X509ChainElement_0;

		// Token: 0x0400107B RID: 4219
		private static readonly IntPtr NativeMethodInfoPtr_IsSignedWith_Private_Boolean_X509Certificate2_AsymmetricAlgorithm_0;

		// Token: 0x0400107C RID: 4220
		private static readonly IntPtr NativeMethodInfoPtr_GetSubjectKeyIdentifier_Private_String_X509Certificate2_0;

		// Token: 0x0400107D RID: 4221
		private static readonly IntPtr NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Certificate2_0;

		// Token: 0x0400107E RID: 4222
		private static readonly IntPtr NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Crl_0;

		// Token: 0x0400107F RID: 4223
		private static readonly IntPtr NativeMethodInfoPtr_GetAuthorityKeyIdentifier_Private_Static_String_X509Extension_0;

		// Token: 0x04001080 RID: 4224
		private static readonly IntPtr NativeMethodInfoPtr_CheckRevocationOnChain_Private_Void_X509ChainStatusFlags_0;

		// Token: 0x04001081 RID: 4225
		private static readonly IntPtr NativeMethodInfoPtr_CheckRevocation_Private_X509ChainStatusFlags_X509Certificate2_Int32_Boolean_0;

		// Token: 0x04001082 RID: 4226
		private static readonly IntPtr NativeMethodInfoPtr_CheckRevocation_Private_X509ChainStatusFlags_X509Certificate2_X509Certificate2_Boolean_0;

		// Token: 0x04001083 RID: 4227
		private static readonly IntPtr NativeMethodInfoPtr_CheckCrls_Private_Static_X509Crl_String_String_X509Store_0;

		// Token: 0x04001084 RID: 4228
		private static readonly IntPtr NativeMethodInfoPtr_FindCrl_Private_X509Crl_X509Certificate2_0;

		// Token: 0x04001085 RID: 4229
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCrlExtensions_Private_Boolean_X509Crl_0;

		// Token: 0x04001086 RID: 4230
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCrlEntryExtensions_Private_Boolean_X509CrlEntry_0;
	}
}
