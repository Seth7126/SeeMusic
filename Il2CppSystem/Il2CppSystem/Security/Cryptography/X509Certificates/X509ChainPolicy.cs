using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200015E RID: 350
	public sealed class X509ChainPolicy : Object
	{
		// Token: 0x06001438 RID: 5176 RVA: 0x00069064 File Offset: 0x00067264
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 587413, RefRangeEnd = 587416, XrefRangeStart = 587394, XrefRangeEnd = 587413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509ChainPolicy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x000690B0 File Offset: 0x000672B0
		// (set) Token: 0x0600143A RID: 5178 RVA: 0x00069108 File Offset: 0x00067308
		public unsafe X509Certificate2Collection ExtraStore
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 587453, RefRangeEnd = 587454, XrefRangeStart = 587416, XrefRangeEnd = 587453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_get_ExtraStore_Public_get_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_set_ExtraStore_Internal_set_Void_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x00069164 File Offset: 0x00067364
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x000691B4 File Offset: 0x000673B4
		public unsafe X509RevocationFlag RevocationFlag
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_get_RevocationFlag_Public_get_X509RevocationFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 587454, RefRangeEnd = 587455, XrefRangeStart = 587454, XrefRangeEnd = 587454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_set_RevocationFlag_Public_set_Void_X509RevocationFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x00069208 File Offset: 0x00067408
		// (set) Token: 0x0600143E RID: 5182 RVA: 0x00069258 File Offset: 0x00067458
		public unsafe X509RevocationMode RevocationMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_get_RevocationMode_Public_get_X509RevocationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 587455, RefRangeEnd = 587457, XrefRangeStart = 587455, XrefRangeEnd = 587455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_set_RevocationMode_Public_set_Void_X509RevocationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (set) Token: 0x0600143F RID: 5183 RVA: 0x000692AC File Offset: 0x000674AC
		public unsafe TimeSpan UrlRetrievalTimeout
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_set_UrlRetrievalTimeout_Public_set_Void_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x00069300 File Offset: 0x00067500
		// (set) Token: 0x06001441 RID: 5185 RVA: 0x00069350 File Offset: 0x00067550
		public unsafe X509VerificationFlags VerificationFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_get_VerificationFlags_Public_get_X509VerificationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 587457, RefRangeEnd = 587458, XrefRangeStart = 587457, XrefRangeEnd = 587457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_set_VerificationFlags_Public_set_Void_X509VerificationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x000693A4 File Offset: 0x000675A4
		public unsafe DateTime VerificationTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_get_VerificationTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x000693F4 File Offset: 0x000675F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587458, XrefRangeEnd = 587476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainPolicy.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x00069438 File Offset: 0x00067638
		// Note: this type is marked as 'beforefieldinit'.
		static X509ChainPolicy()
		{
			Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509ChainPolicy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr);
			X509ChainPolicy.NativeFieldInfoPtr_apps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "apps");
			X509ChainPolicy.NativeFieldInfoPtr_cert = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "cert");
			X509ChainPolicy.NativeFieldInfoPtr_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "store");
			X509ChainPolicy.NativeFieldInfoPtr_store2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "store2");
			X509ChainPolicy.NativeFieldInfoPtr_rflag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "rflag");
			X509ChainPolicy.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "mode");
			X509ChainPolicy.NativeFieldInfoPtr_timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "timeout");
			X509ChainPolicy.NativeFieldInfoPtr_vflags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "vflags");
			X509ChainPolicy.NativeFieldInfoPtr_vtime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, "vtime");
			X509ChainPolicy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665941);
			X509ChainPolicy.NativeMethodInfoPtr_get_ExtraStore_Public_get_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665942);
			X509ChainPolicy.NativeMethodInfoPtr_set_ExtraStore_Internal_set_Void_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665943);
			X509ChainPolicy.NativeMethodInfoPtr_get_RevocationFlag_Public_get_X509RevocationFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665944);
			X509ChainPolicy.NativeMethodInfoPtr_set_RevocationFlag_Public_set_Void_X509RevocationFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665945);
			X509ChainPolicy.NativeMethodInfoPtr_get_RevocationMode_Public_get_X509RevocationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665946);
			X509ChainPolicy.NativeMethodInfoPtr_set_RevocationMode_Public_set_Void_X509RevocationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665947);
			X509ChainPolicy.NativeMethodInfoPtr_set_UrlRetrievalTimeout_Public_set_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665948);
			X509ChainPolicy.NativeMethodInfoPtr_get_VerificationFlags_Public_get_X509VerificationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665949);
			X509ChainPolicy.NativeMethodInfoPtr_set_VerificationFlags_Public_set_Void_X509VerificationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665950);
			X509ChainPolicy.NativeMethodInfoPtr_get_VerificationTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665951);
			X509ChainPolicy.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainPolicy>.NativeClassPtr, 100665952);
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0000257C File Offset: 0x0000077C
		public X509ChainPolicy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x0006960C File Offset: 0x0006780C
		// (set) Token: 0x06001447 RID: 5191 RVA: 0x00069640 File Offset: 0x00067840
		public unsafe OidCollection apps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_apps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OidCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_apps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x00069668 File Offset: 0x00067868
		// (set) Token: 0x06001449 RID: 5193 RVA: 0x0006969C File Offset: 0x0006789C
		public unsafe OidCollection cert
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_cert);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OidCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_cert), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x000696C4 File Offset: 0x000678C4
		// (set) Token: 0x0600144B RID: 5195 RVA: 0x000696F8 File Offset: 0x000678F8
		public unsafe X509CertificateCollection store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x00069720 File Offset: 0x00067920
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x00069754 File Offset: 0x00067954
		public unsafe X509Certificate2Collection store2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_store2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_store2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x0006977C File Offset: 0x0006797C
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x000697A4 File Offset: 0x000679A4
		public unsafe X509RevocationFlag rflag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_rflag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_rflag)) = value;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x000697C8 File Offset: 0x000679C8
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x000697F0 File Offset: 0x000679F0
		public unsafe X509RevocationMode mode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_mode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_mode)) = value;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x00069814 File Offset: 0x00067A14
		// (set) Token: 0x06001453 RID: 5203 RVA: 0x0006983C File Offset: 0x00067A3C
		public unsafe TimeSpan timeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_timeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_timeout)) = value;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x00069860 File Offset: 0x00067A60
		// (set) Token: 0x06001455 RID: 5205 RVA: 0x00069888 File Offset: 0x00067A88
		public unsafe X509VerificationFlags vflags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_vflags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_vflags)) = value;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x000698AC File Offset: 0x00067AAC
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x000698D4 File Offset: 0x00067AD4
		public unsafe DateTime vtime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_vtime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainPolicy.NativeFieldInfoPtr_vtime)) = value;
			}
		}

		// Token: 0x04001087 RID: 4231
		private static readonly IntPtr NativeFieldInfoPtr_apps;

		// Token: 0x04001088 RID: 4232
		private static readonly IntPtr NativeFieldInfoPtr_cert;

		// Token: 0x04001089 RID: 4233
		private static readonly IntPtr NativeFieldInfoPtr_store;

		// Token: 0x0400108A RID: 4234
		private static readonly IntPtr NativeFieldInfoPtr_store2;

		// Token: 0x0400108B RID: 4235
		private static readonly IntPtr NativeFieldInfoPtr_rflag;

		// Token: 0x0400108C RID: 4236
		private static readonly IntPtr NativeFieldInfoPtr_mode;

		// Token: 0x0400108D RID: 4237
		private static readonly IntPtr NativeFieldInfoPtr_timeout;

		// Token: 0x0400108E RID: 4238
		private static readonly IntPtr NativeFieldInfoPtr_vflags;

		// Token: 0x0400108F RID: 4239
		private static readonly IntPtr NativeFieldInfoPtr_vtime;

		// Token: 0x04001090 RID: 4240
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001091 RID: 4241
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtraStore_Public_get_X509Certificate2Collection_0;

		// Token: 0x04001092 RID: 4242
		private static readonly IntPtr NativeMethodInfoPtr_set_ExtraStore_Internal_set_Void_X509Certificate2Collection_0;

		// Token: 0x04001093 RID: 4243
		private static readonly IntPtr NativeMethodInfoPtr_get_RevocationFlag_Public_get_X509RevocationFlag_0;

		// Token: 0x04001094 RID: 4244
		private static readonly IntPtr NativeMethodInfoPtr_set_RevocationFlag_Public_set_Void_X509RevocationFlag_0;

		// Token: 0x04001095 RID: 4245
		private static readonly IntPtr NativeMethodInfoPtr_get_RevocationMode_Public_get_X509RevocationMode_0;

		// Token: 0x04001096 RID: 4246
		private static readonly IntPtr NativeMethodInfoPtr_set_RevocationMode_Public_set_Void_X509RevocationMode_0;

		// Token: 0x04001097 RID: 4247
		private static readonly IntPtr NativeMethodInfoPtr_set_UrlRetrievalTimeout_Public_set_Void_TimeSpan_0;

		// Token: 0x04001098 RID: 4248
		private static readonly IntPtr NativeMethodInfoPtr_get_VerificationFlags_Public_get_X509VerificationFlags_0;

		// Token: 0x04001099 RID: 4249
		private static readonly IntPtr NativeMethodInfoPtr_set_VerificationFlags_Public_set_Void_X509VerificationFlags_0;

		// Token: 0x0400109A RID: 4250
		private static readonly IntPtr NativeMethodInfoPtr_get_VerificationTime_Public_get_DateTime_0;

		// Token: 0x0400109B RID: 4251
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;
	}
}
