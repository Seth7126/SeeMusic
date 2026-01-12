using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Btls
{
	// Token: 0x02000097 RID: 151
	public class MonoBtlsX509LookupMonoCollection : MonoBtlsX509LookupMono
	{
		// Token: 0x060005CB RID: 1483 RVA: 0x0001EBB4 File Offset: 0x0001CDB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565434, XrefRangeEnd = 565436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509LookupMonoCollection(X509CertificateCollection collection, MonoBtlsX509TrustKind trust)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trust;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMonoCollection.NativeMethodInfoPtr__ctor_Internal_Void_X509CertificateCollection_MonoBtlsX509TrustKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001EC2C File Offset: 0x0001CE2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565462, RefRangeEnd = 565463, XrefRangeStart = 565436, XrefRangeEnd = 565462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMonoCollection.NativeMethodInfoPtr_Initialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001EC70 File Offset: 0x0001CE70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565463, XrefRangeEnd = 565467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override MonoBtlsX509 OnGetBySubject(MonoBtlsX509Name name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509LookupMonoCollection.NativeMethodInfoPtr_OnGetBySubject_Protected_Virtual_MonoBtlsX509_MonoBtlsX509Name_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509>(intPtr3) : null;
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001ECE8 File Offset: 0x0001CEE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565467, XrefRangeEnd = 565475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509LookupMonoCollection.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001ED38 File Offset: 0x0001CF38
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509LookupMonoCollection()
		{
			Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509LookupMonoCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr);
			MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_hashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr, "hashes");
			MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_certificates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr, "certificates");
			MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_collection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr, "collection");
			MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_trust = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr, "trust");
			MonoBtlsX509LookupMonoCollection.NativeMethodInfoPtr__ctor_Internal_Void_X509CertificateCollection_MonoBtlsX509TrustKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr, 100663986);
			MonoBtlsX509LookupMonoCollection.NativeMethodInfoPtr_Initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr, 100663987);
			MonoBtlsX509LookupMonoCollection.NativeMethodInfoPtr_OnGetBySubject_Protected_Virtual_MonoBtlsX509_MonoBtlsX509Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr, 100663988);
			MonoBtlsX509LookupMonoCollection.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMonoCollection>.NativeClassPtr, 100663989);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001EE08 File Offset: 0x0001D008
		public MonoBtlsX509LookupMonoCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001EE14 File Offset: 0x0001D014
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0001EE48 File Offset: 0x0001D048
		public unsafe Il2CppStructArray<long> hashes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_hashes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_hashes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001EE70 File Offset: 0x0001D070
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001EEA4 File Offset: 0x0001D0A4
		public unsafe Il2CppReferenceArray<MonoBtlsX509> certificates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_certificates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MonoBtlsX509>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_certificates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001EECC File Offset: 0x0001D0CC
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001EF00 File Offset: 0x0001D100
		public unsafe X509CertificateCollection collection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_collection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_collection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001EF28 File Offset: 0x0001D128
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0001EF50 File Offset: 0x0001D150
		public unsafe MonoBtlsX509TrustKind trust
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_trust);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMonoCollection.NativeFieldInfoPtr_trust)) = value;
			}
		}

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeFieldInfoPtr_hashes;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeFieldInfoPtr_certificates;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeFieldInfoPtr_collection;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeFieldInfoPtr_trust;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_X509CertificateCollection_MonoBtlsX509TrustKind_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_OnGetBySubject_Protected_Virtual_MonoBtlsX509_MonoBtlsX509Name_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_Close_Protected_Virtual_Void_0;
	}
}
