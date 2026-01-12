using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Net.Security;

namespace Il2CppSystem.Net
{
	// Token: 0x02000209 RID: 521
	public class ServicePointManager : Object
	{
		// Token: 0x06001E90 RID: 7824 RVA: 0x0009AD64 File Offset: 0x00098F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598657, XrefRangeEnd = 598661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICertificatePolicy GetLegacyCertificatePolicy()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_GetLegacyCertificatePolicy_Internal_Static_ICertificatePolicy_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICertificatePolicy>(intPtr3) : null;
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06001E91 RID: 7825 RVA: 0x0009ADAC File Offset: 0x00098FAC
		public unsafe static bool CheckCertificateRevocationList
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598661, XrefRangeEnd = 598665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_get_CheckCertificateRevocationList_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06001E92 RID: 7826 RVA: 0x0009ADF0 File Offset: 0x00098FF0
		public unsafe static int DnsRefreshTimeout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598665, XrefRangeEnd = 598669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_get_DnsRefreshTimeout_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06001E93 RID: 7827 RVA: 0x0009AE34 File Offset: 0x00099034
		public unsafe static SecurityProtocolType SecurityProtocol
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598669, XrefRangeEnd = 598673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_get_SecurityProtocol_Public_Static_get_SecurityProtocolType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x0009AE78 File Offset: 0x00099078
		public unsafe static ServerCertValidationCallback ServerCertValidationCallback
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598673, XrefRangeEnd = 598677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_get_ServerCertValidationCallback_Internal_Static_get_ServerCertValidationCallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServerCertValidationCallback>(intPtr3) : null;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06001E95 RID: 7829 RVA: 0x0009AEC0 File Offset: 0x000990C0
		public unsafe static RemoteCertificateValidationCallback ServerCertificateValidationCallback
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598683, RefRangeEnd = 598684, XrefRangeStart = 598677, XrefRangeEnd = 598683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_get_ServerCertificateValidationCallback_Public_Static_get_RemoteCertificateValidationCallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RemoteCertificateValidationCallback>(intPtr3) : null;
			}
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x0009AF08 File Offset: 0x00099108
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598777, RefRangeEnd = 598778, XrefRangeStart = 598684, XrefRangeEnd = 598777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ServicePoint FindServicePoint(Uri address, IWebProxy proxy)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_FindServicePoint_Public_Static_ServicePoint_Uri_IWebProxy_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePoint>(intPtr3) : null;
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x0009AF80 File Offset: 0x00099180
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598810, RefRangeEnd = 598811, XrefRangeStart = 598778, XrefRangeEnd = 598810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CloseConnectionGroup(string connectionGroupName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(connectionGroupName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_CloseConnectionGroup_Internal_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x0009AFCC File Offset: 0x000991CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598811, XrefRangeEnd = 598818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveServicePoint(ServicePoint sp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.NativeMethodInfoPtr_RemoveServicePoint_Internal_Static_Void_ServicePoint_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x0009B018 File Offset: 0x00099218
		// Note: this type is marked as 'beforefieldinit'.
		static ServicePointManager()
		{
			Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ServicePointManager");
			ServicePointManager.NativeFieldInfoPtr_servicePoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "servicePoints");
			ServicePointManager.NativeFieldInfoPtr_policy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "policy");
			ServicePointManager.NativeFieldInfoPtr_defaultConnectionLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "defaultConnectionLimit");
			ServicePointManager.NativeFieldInfoPtr_maxServicePointIdleTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "maxServicePointIdleTime");
			ServicePointManager.NativeFieldInfoPtr_maxServicePoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "maxServicePoints");
			ServicePointManager.NativeFieldInfoPtr_dnsRefreshTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "dnsRefreshTimeout");
			ServicePointManager.NativeFieldInfoPtr__checkCRL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "_checkCRL");
			ServicePointManager.NativeFieldInfoPtr__securityProtocol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "_securityProtocol");
			ServicePointManager.NativeFieldInfoPtr_expectContinue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "expectContinue");
			ServicePointManager.NativeFieldInfoPtr_useNagle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "useNagle");
			ServicePointManager.NativeFieldInfoPtr_server_cert_cb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "server_cert_cb");
			ServicePointManager.NativeFieldInfoPtr_tcp_keepalive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "tcp_keepalive");
			ServicePointManager.NativeFieldInfoPtr_tcp_keepalive_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "tcp_keepalive_time");
			ServicePointManager.NativeFieldInfoPtr_tcp_keepalive_interval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "tcp_keepalive_interval");
			ServicePointManager.NativeMethodInfoPtr_GetLegacyCertificatePolicy_Internal_Static_ICertificatePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667091);
			ServicePointManager.NativeMethodInfoPtr_get_CheckCertificateRevocationList_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667092);
			ServicePointManager.NativeMethodInfoPtr_get_DnsRefreshTimeout_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667093);
			ServicePointManager.NativeMethodInfoPtr_get_SecurityProtocol_Public_Static_get_SecurityProtocolType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667094);
			ServicePointManager.NativeMethodInfoPtr_get_ServerCertValidationCallback_Internal_Static_get_ServerCertValidationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667095);
			ServicePointManager.NativeMethodInfoPtr_get_ServerCertificateValidationCallback_Public_Static_get_RemoteCertificateValidationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667096);
			ServicePointManager.NativeMethodInfoPtr_FindServicePoint_Public_Static_ServicePoint_Uri_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667097);
			ServicePointManager.NativeMethodInfoPtr_CloseConnectionGroup_Internal_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667098);
			ServicePointManager.NativeMethodInfoPtr_RemoveServicePoint_Internal_Static_Void_ServicePoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, 100667099);
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x0000257C File Offset: 0x0000077C
		public ServicePointManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06001E9B RID: 7835 RVA: 0x0009B20C File Offset: 0x0009940C
		// (set) Token: 0x06001E9C RID: 7836 RVA: 0x0009B237 File Offset: 0x00099437
		public unsafe static ConcurrentDictionary<ServicePointManager.SPKey, ServicePoint> servicePoints
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_servicePoints, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<ServicePointManager.SPKey, ServicePoint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_servicePoints, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06001E9D RID: 7837 RVA: 0x0009B24C File Offset: 0x0009944C
		// (set) Token: 0x06001E9E RID: 7838 RVA: 0x0009B277 File Offset: 0x00099477
		public unsafe static ICertificatePolicy policy
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_policy, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICertificatePolicy>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_policy, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06001E9F RID: 7839 RVA: 0x0009B28C File Offset: 0x0009948C
		// (set) Token: 0x06001EA0 RID: 7840 RVA: 0x0009B2AA File Offset: 0x000994AA
		public unsafe static int defaultConnectionLimit
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_defaultConnectionLimit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_defaultConnectionLimit, (void*)(&value));
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x0009B2BC File Offset: 0x000994BC
		// (set) Token: 0x06001EA2 RID: 7842 RVA: 0x0009B2DA File Offset: 0x000994DA
		public unsafe static int maxServicePointIdleTime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_maxServicePointIdleTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_maxServicePointIdleTime, (void*)(&value));
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x0009B2EC File Offset: 0x000994EC
		// (set) Token: 0x06001EA4 RID: 7844 RVA: 0x0009B30A File Offset: 0x0009950A
		public unsafe static int maxServicePoints
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_maxServicePoints, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_maxServicePoints, (void*)(&value));
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x0009B31C File Offset: 0x0009951C
		// (set) Token: 0x06001EA6 RID: 7846 RVA: 0x0009B33A File Offset: 0x0009953A
		public unsafe static int dnsRefreshTimeout
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_dnsRefreshTimeout, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_dnsRefreshTimeout, (void*)(&value));
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x0009B34C File Offset: 0x0009954C
		// (set) Token: 0x06001EA8 RID: 7848 RVA: 0x0009B36A File Offset: 0x0009956A
		public unsafe static bool _checkCRL
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr__checkCRL, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr__checkCRL, (void*)(&value));
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06001EA9 RID: 7849 RVA: 0x0009B37C File Offset: 0x0009957C
		// (set) Token: 0x06001EAA RID: 7850 RVA: 0x0009B39A File Offset: 0x0009959A
		public unsafe static SecurityProtocolType _securityProtocol
		{
			get
			{
				SecurityProtocolType securityProtocolType;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr__securityProtocol, (void*)(&securityProtocolType));
				return securityProtocolType;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr__securityProtocol, (void*)(&value));
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06001EAB RID: 7851 RVA: 0x0009B3AC File Offset: 0x000995AC
		// (set) Token: 0x06001EAC RID: 7852 RVA: 0x0009B3CA File Offset: 0x000995CA
		public unsafe static bool expectContinue
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_expectContinue, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_expectContinue, (void*)(&value));
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06001EAD RID: 7853 RVA: 0x0009B3DC File Offset: 0x000995DC
		// (set) Token: 0x06001EAE RID: 7854 RVA: 0x0009B3FA File Offset: 0x000995FA
		public unsafe static bool useNagle
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_useNagle, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_useNagle, (void*)(&value));
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06001EAF RID: 7855 RVA: 0x0009B40C File Offset: 0x0009960C
		// (set) Token: 0x06001EB0 RID: 7856 RVA: 0x0009B437 File Offset: 0x00099637
		public unsafe static ServerCertValidationCallback server_cert_cb
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_server_cert_cb, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServerCertValidationCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_server_cert_cb, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x0009B44C File Offset: 0x0009964C
		// (set) Token: 0x06001EB2 RID: 7858 RVA: 0x0009B46A File Offset: 0x0009966A
		public unsafe static bool tcp_keepalive
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_tcp_keepalive, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_tcp_keepalive, (void*)(&value));
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06001EB3 RID: 7859 RVA: 0x0009B47C File Offset: 0x0009967C
		// (set) Token: 0x06001EB4 RID: 7860 RVA: 0x0009B49A File Offset: 0x0009969A
		public unsafe static int tcp_keepalive_time
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_tcp_keepalive_time, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_tcp_keepalive_time, (void*)(&value));
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x0009B4AC File Offset: 0x000996AC
		// (set) Token: 0x06001EB6 RID: 7862 RVA: 0x0009B4CA File Offset: 0x000996CA
		public unsafe static int tcp_keepalive_interval
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ServicePointManager.NativeFieldInfoPtr_tcp_keepalive_interval, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ServicePointManager.NativeFieldInfoPtr_tcp_keepalive_interval, (void*)(&value));
			}
		}

		// Token: 0x0400188A RID: 6282
		private static readonly IntPtr NativeFieldInfoPtr_servicePoints;

		// Token: 0x0400188B RID: 6283
		private static readonly IntPtr NativeFieldInfoPtr_policy;

		// Token: 0x0400188C RID: 6284
		private static readonly IntPtr NativeFieldInfoPtr_defaultConnectionLimit;

		// Token: 0x0400188D RID: 6285
		private static readonly IntPtr NativeFieldInfoPtr_maxServicePointIdleTime;

		// Token: 0x0400188E RID: 6286
		private static readonly IntPtr NativeFieldInfoPtr_maxServicePoints;

		// Token: 0x0400188F RID: 6287
		private static readonly IntPtr NativeFieldInfoPtr_dnsRefreshTimeout;

		// Token: 0x04001890 RID: 6288
		private static readonly IntPtr NativeFieldInfoPtr__checkCRL;

		// Token: 0x04001891 RID: 6289
		private static readonly IntPtr NativeFieldInfoPtr__securityProtocol;

		// Token: 0x04001892 RID: 6290
		private static readonly IntPtr NativeFieldInfoPtr_expectContinue;

		// Token: 0x04001893 RID: 6291
		private static readonly IntPtr NativeFieldInfoPtr_useNagle;

		// Token: 0x04001894 RID: 6292
		private static readonly IntPtr NativeFieldInfoPtr_server_cert_cb;

		// Token: 0x04001895 RID: 6293
		private static readonly IntPtr NativeFieldInfoPtr_tcp_keepalive;

		// Token: 0x04001896 RID: 6294
		private static readonly IntPtr NativeFieldInfoPtr_tcp_keepalive_time;

		// Token: 0x04001897 RID: 6295
		private static readonly IntPtr NativeFieldInfoPtr_tcp_keepalive_interval;

		// Token: 0x04001898 RID: 6296
		private static readonly IntPtr NativeMethodInfoPtr_GetLegacyCertificatePolicy_Internal_Static_ICertificatePolicy_0;

		// Token: 0x04001899 RID: 6297
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckCertificateRevocationList_Public_Static_get_Boolean_0;

		// Token: 0x0400189A RID: 6298
		private static readonly IntPtr NativeMethodInfoPtr_get_DnsRefreshTimeout_Public_Static_get_Int32_0;

		// Token: 0x0400189B RID: 6299
		private static readonly IntPtr NativeMethodInfoPtr_get_SecurityProtocol_Public_Static_get_SecurityProtocolType_0;

		// Token: 0x0400189C RID: 6300
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerCertValidationCallback_Internal_Static_get_ServerCertValidationCallback_0;

		// Token: 0x0400189D RID: 6301
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerCertificateValidationCallback_Public_Static_get_RemoteCertificateValidationCallback_0;

		// Token: 0x0400189E RID: 6302
		private static readonly IntPtr NativeMethodInfoPtr_FindServicePoint_Public_Static_ServicePoint_Uri_IWebProxy_0;

		// Token: 0x0400189F RID: 6303
		private static readonly IntPtr NativeMethodInfoPtr_CloseConnectionGroup_Internal_Static_Void_String_0;

		// Token: 0x040018A0 RID: 6304
		private static readonly IntPtr NativeMethodInfoPtr_RemoveServicePoint_Internal_Static_Void_ServicePoint_0;

		// Token: 0x0200020A RID: 522
		public class SPKey : Object
		{
			// Token: 0x06001EB7 RID: 7863 RVA: 0x0009B4DC File Offset: 0x000996DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SPKey(Uri uri, Uri proxy, bool use_connect)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxy);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use_connect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.SPKey.NativeMethodInfoPtr__ctor_Public_Void_Uri_Uri_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000994 RID: 2452
			// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x0009B56C File Offset: 0x0009976C
			public unsafe bool UsesProxy
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 598644, RefRangeEnd = 598647, XrefRangeStart = 598640, XrefRangeEnd = 598644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePointManager.SPKey.NativeMethodInfoPtr_get_UsesProxy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001EB9 RID: 7865 RVA: 0x0009B5BC File Offset: 0x000997BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598647, XrefRangeEnd = 598652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ServicePointManager.SPKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001EBA RID: 7866 RVA: 0x0009B618 File Offset: 0x00099818
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598652, XrefRangeEnd = 598657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ServicePointManager.SPKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001EBB RID: 7867 RVA: 0x0009B68C File Offset: 0x0009988C
			// Note: this type is marked as 'beforefieldinit'.
			static SPKey()
			{
				Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ServicePointManager>.NativeClassPtr, "SPKey");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr);
				ServicePointManager.SPKey.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr, "uri");
				ServicePointManager.SPKey.NativeFieldInfoPtr_proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr, "proxy");
				ServicePointManager.SPKey.NativeFieldInfoPtr_use_connect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr, "use_connect");
				ServicePointManager.SPKey.NativeMethodInfoPtr__ctor_Public_Void_Uri_Uri_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr, 100667100);
				ServicePointManager.SPKey.NativeMethodInfoPtr_get_UsesProxy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr, 100667101);
				ServicePointManager.SPKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr, 100667102);
				ServicePointManager.SPKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePointManager.SPKey>.NativeClassPtr, 100667103);
			}

			// Token: 0x06001EBC RID: 7868 RVA: 0x0000257C File Offset: 0x0000077C
			public SPKey(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000991 RID: 2449
			// (get) Token: 0x06001EBD RID: 7869 RVA: 0x0009B744 File Offset: 0x00099944
			// (set) Token: 0x06001EBE RID: 7870 RVA: 0x0009B778 File Offset: 0x00099978
			public unsafe Uri uri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointManager.SPKey.NativeFieldInfoPtr_uri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointManager.SPKey.NativeFieldInfoPtr_uri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000992 RID: 2450
			// (get) Token: 0x06001EBF RID: 7871 RVA: 0x0009B7A0 File Offset: 0x000999A0
			// (set) Token: 0x06001EC0 RID: 7872 RVA: 0x0009B7D4 File Offset: 0x000999D4
			public unsafe Uri proxy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointManager.SPKey.NativeFieldInfoPtr_proxy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointManager.SPKey.NativeFieldInfoPtr_proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000993 RID: 2451
			// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x0009B7FC File Offset: 0x000999FC
			// (set) Token: 0x06001EC2 RID: 7874 RVA: 0x0009B824 File Offset: 0x00099A24
			public unsafe bool use_connect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointManager.SPKey.NativeFieldInfoPtr_use_connect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePointManager.SPKey.NativeFieldInfoPtr_use_connect)) = value;
				}
			}

			// Token: 0x040018A1 RID: 6305
			private static readonly IntPtr NativeFieldInfoPtr_uri;

			// Token: 0x040018A2 RID: 6306
			private static readonly IntPtr NativeFieldInfoPtr_proxy;

			// Token: 0x040018A3 RID: 6307
			private static readonly IntPtr NativeFieldInfoPtr_use_connect;

			// Token: 0x040018A4 RID: 6308
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Uri_Uri_Boolean_0;

			// Token: 0x040018A5 RID: 6309
			private static readonly IntPtr NativeMethodInfoPtr_get_UsesProxy_Public_get_Boolean_0;

			// Token: 0x040018A6 RID: 6310
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x040018A7 RID: 6311
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;
		}
	}
}
