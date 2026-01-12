using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Lifetime
{
	// Token: 0x0200044C RID: 1100
	public sealed class LifetimeServices : Object
	{
		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060035C8 RID: 13768 RVA: 0x0012CA70 File Offset: 0x0012AC70
		// (set) Token: 0x060035C9 RID: 13769 RVA: 0x0012CAB4 File Offset: 0x0012ACB4
		public unsafe static TimeSpan LeaseManagerPollTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322222, XrefRangeEnd = 1322226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_get_LeaseManagerPollTime_Public_Static_get_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1322233, RefRangeEnd = 1322234, XrefRangeStart = 1322226, XrefRangeEnd = 1322233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_set_LeaseManagerPollTime_Public_Static_set_Void_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060035CA RID: 13770 RVA: 0x0012CAFC File Offset: 0x0012ACFC
		// (set) Token: 0x060035CB RID: 13771 RVA: 0x0012CB40 File Offset: 0x0012AD40
		public unsafe static TimeSpan LeaseTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322234, XrefRangeEnd = 1322238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_get_LeaseTime_Public_Static_get_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322238, XrefRangeEnd = 1322242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_set_LeaseTime_Public_Static_set_Void_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060035CC RID: 13772 RVA: 0x0012CB88 File Offset: 0x0012AD88
		// (set) Token: 0x060035CD RID: 13773 RVA: 0x0012CBCC File Offset: 0x0012ADCC
		public unsafe static TimeSpan RenewOnCallTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322242, XrefRangeEnd = 1322246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_get_RenewOnCallTime_Public_Static_get_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322246, XrefRangeEnd = 1322250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_set_RenewOnCallTime_Public_Static_set_Void_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060035CE RID: 13774 RVA: 0x0012CC14 File Offset: 0x0012AE14
		// (set) Token: 0x060035CF RID: 13775 RVA: 0x0012CC58 File Offset: 0x0012AE58
		public unsafe static TimeSpan SponsorshipTimeout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322250, XrefRangeEnd = 1322254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_get_SponsorshipTimeout_Public_Static_get_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322254, XrefRangeEnd = 1322258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_set_SponsorshipTimeout_Public_Static_set_Void_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060035D0 RID: 13776 RVA: 0x0012CCA0 File Offset: 0x0012AEA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322258, XrefRangeEnd = 1322288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TrackLifetime(ServerIdentity identity)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LifetimeServices.NativeMethodInfoPtr_TrackLifetime_Internal_Static_Void_ServerIdentity_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060035D1 RID: 13777 RVA: 0x0012CCEC File Offset: 0x0012AEEC
		// Note: this type is marked as 'beforefieldinit'.
		static LifetimeServices()
		{
			Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Lifetime", "LifetimeServices");
			LifetimeServices.NativeFieldInfoPtr__leaseManagerPollTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, "_leaseManagerPollTime");
			LifetimeServices.NativeFieldInfoPtr__leaseTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, "_leaseTime");
			LifetimeServices.NativeFieldInfoPtr__renewOnCallTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, "_renewOnCallTime");
			LifetimeServices.NativeFieldInfoPtr__sponsorshipTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, "_sponsorshipTimeout");
			LifetimeServices.NativeFieldInfoPtr__leaseManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, "_leaseManager");
			LifetimeServices.NativeMethodInfoPtr_get_LeaseManagerPollTime_Public_Static_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670846);
			LifetimeServices.NativeMethodInfoPtr_set_LeaseManagerPollTime_Public_Static_set_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670847);
			LifetimeServices.NativeMethodInfoPtr_get_LeaseTime_Public_Static_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670848);
			LifetimeServices.NativeMethodInfoPtr_set_LeaseTime_Public_Static_set_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670849);
			LifetimeServices.NativeMethodInfoPtr_get_RenewOnCallTime_Public_Static_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670850);
			LifetimeServices.NativeMethodInfoPtr_set_RenewOnCallTime_Public_Static_set_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670851);
			LifetimeServices.NativeMethodInfoPtr_get_SponsorshipTimeout_Public_Static_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670852);
			LifetimeServices.NativeMethodInfoPtr_set_SponsorshipTimeout_Public_Static_set_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670853);
			LifetimeServices.NativeMethodInfoPtr_TrackLifetime_Internal_Static_Void_ServerIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifetimeServices>.NativeClassPtr, 100670854);
		}

		// Token: 0x060035D2 RID: 13778 RVA: 0x0000215C File Offset: 0x0000035C
		public LifetimeServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x060035D3 RID: 13779 RVA: 0x0012CE2C File Offset: 0x0012B02C
		// (set) Token: 0x060035D4 RID: 13780 RVA: 0x0012CE4A File Offset: 0x0012B04A
		public unsafe static TimeSpan _leaseManagerPollTime
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(LifetimeServices.NativeFieldInfoPtr__leaseManagerPollTime, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LifetimeServices.NativeFieldInfoPtr__leaseManagerPollTime, (void*)(&value));
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x060035D5 RID: 13781 RVA: 0x0012CE5C File Offset: 0x0012B05C
		// (set) Token: 0x060035D6 RID: 13782 RVA: 0x0012CE7A File Offset: 0x0012B07A
		public unsafe static TimeSpan _leaseTime
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(LifetimeServices.NativeFieldInfoPtr__leaseTime, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LifetimeServices.NativeFieldInfoPtr__leaseTime, (void*)(&value));
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x060035D7 RID: 13783 RVA: 0x0012CE8C File Offset: 0x0012B08C
		// (set) Token: 0x060035D8 RID: 13784 RVA: 0x0012CEAA File Offset: 0x0012B0AA
		public unsafe static TimeSpan _renewOnCallTime
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(LifetimeServices.NativeFieldInfoPtr__renewOnCallTime, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LifetimeServices.NativeFieldInfoPtr__renewOnCallTime, (void*)(&value));
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x0012CEBC File Offset: 0x0012B0BC
		// (set) Token: 0x060035DA RID: 13786 RVA: 0x0012CEDA File Offset: 0x0012B0DA
		public unsafe static TimeSpan _sponsorshipTimeout
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(LifetimeServices.NativeFieldInfoPtr__sponsorshipTimeout, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LifetimeServices.NativeFieldInfoPtr__sponsorshipTimeout, (void*)(&value));
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x0012CEEC File Offset: 0x0012B0EC
		// (set) Token: 0x060035DC RID: 13788 RVA: 0x0012CF17 File Offset: 0x0012B117
		public unsafe static LeaseManager _leaseManager
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LifetimeServices.NativeFieldInfoPtr__leaseManager, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LeaseManager>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LifetimeServices.NativeFieldInfoPtr__leaseManager, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002EC9 RID: 11977
		private static readonly IntPtr NativeFieldInfoPtr__leaseManagerPollTime;

		// Token: 0x04002ECA RID: 11978
		private static readonly IntPtr NativeFieldInfoPtr__leaseTime;

		// Token: 0x04002ECB RID: 11979
		private static readonly IntPtr NativeFieldInfoPtr__renewOnCallTime;

		// Token: 0x04002ECC RID: 11980
		private static readonly IntPtr NativeFieldInfoPtr__sponsorshipTimeout;

		// Token: 0x04002ECD RID: 11981
		private static readonly IntPtr NativeFieldInfoPtr__leaseManager;

		// Token: 0x04002ECE RID: 11982
		private static readonly IntPtr NativeMethodInfoPtr_get_LeaseManagerPollTime_Public_Static_get_TimeSpan_0;

		// Token: 0x04002ECF RID: 11983
		private static readonly IntPtr NativeMethodInfoPtr_set_LeaseManagerPollTime_Public_Static_set_Void_TimeSpan_0;

		// Token: 0x04002ED0 RID: 11984
		private static readonly IntPtr NativeMethodInfoPtr_get_LeaseTime_Public_Static_get_TimeSpan_0;

		// Token: 0x04002ED1 RID: 11985
		private static readonly IntPtr NativeMethodInfoPtr_set_LeaseTime_Public_Static_set_Void_TimeSpan_0;

		// Token: 0x04002ED2 RID: 11986
		private static readonly IntPtr NativeMethodInfoPtr_get_RenewOnCallTime_Public_Static_get_TimeSpan_0;

		// Token: 0x04002ED3 RID: 11987
		private static readonly IntPtr NativeMethodInfoPtr_set_RenewOnCallTime_Public_Static_set_Void_TimeSpan_0;

		// Token: 0x04002ED4 RID: 11988
		private static readonly IntPtr NativeMethodInfoPtr_get_SponsorshipTimeout_Public_Static_get_TimeSpan_0;

		// Token: 0x04002ED5 RID: 11989
		private static readonly IntPtr NativeMethodInfoPtr_set_SponsorshipTimeout_Public_Static_set_Void_TimeSpan_0;

		// Token: 0x04002ED6 RID: 11990
		private static readonly IntPtr NativeMethodInfoPtr_TrackLifetime_Internal_Static_Void_ServerIdentity_0;
	}
}
