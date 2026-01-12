using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppMono.Btls
{
	// Token: 0x02000094 RID: 148
	public class MonoBtlsX509LookupMono : MonoBtlsObject
	{
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0001E348 File Offset: 0x0001C548
		public new unsafe MonoBtlsX509LookupMono.BoringX509LookupMonoHandle Handle
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 565343, RefRangeEnd = 565345, XrefRangeStart = 565340, XrefRangeEnd = 565343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509LookupMonoHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509LookupMono.BoringX509LookupMonoHandle>(intPtr3) : null;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001E3A0 File Offset: 0x0001C5A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565345, XrefRangeEnd = 565347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_lookup_mono_new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.NativeMethodInfoPtr_mono_btls_x509_lookup_mono_new_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001E3E4 File Offset: 0x0001C5E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565347, XrefRangeEnd = 565349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_x509_lookup_mono_init(IntPtr handle, IntPtr instance, IntPtr by_subject_func)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref by_subject_func;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.NativeMethodInfoPtr_mono_btls_x509_lookup_mono_init_Private_Static_Void_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001E450 File Offset: 0x0001C650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565349, XrefRangeEnd = 565351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_lookup_mono_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.NativeMethodInfoPtr_mono_btls_x509_lookup_mono_free_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001E4A4 File Offset: 0x0001C6A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 565380, RefRangeEnd = 565382, XrefRangeStart = 565351, XrefRangeEnd = 565380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509LookupMono()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001E4F0 File Offset: 0x0001C6F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565382, XrefRangeEnd = 565389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Install(MonoBtlsX509Lookup lookup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lookup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.NativeMethodInfoPtr_Install_Internal_Void_MonoBtlsX509Lookup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001E54C File Offset: 0x0001C74C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 565397, RefRangeEnd = 565398, XrefRangeStart = 565389, XrefRangeEnd = 565397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCertificate(MonoBtlsX509 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.NativeMethodInfoPtr_AddCertificate_Protected_Void_MonoBtlsX509_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001E5A8 File Offset: 0x0001C7A8
		[CallerCount(0)]
		public unsafe virtual MonoBtlsX509 OnGetBySubject(MonoBtlsX509Name name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509LookupMono.NativeMethodInfoPtr_OnGetBySubject_Protected_Abstract_Virtual_New_MonoBtlsX509_MonoBtlsX509Name_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509>(intPtr3) : null;
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001E620 File Offset: 0x0001C820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565398, XrefRangeEnd = 565426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OnGetBySubject(IntPtr instance, IntPtr name_ptr, out IntPtr x509_ptr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name_ptr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x509_ptr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.NativeMethodInfoPtr_OnGetBySubject_Private_Static_Int32_IntPtr_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001E69C File Offset: 0x0001C89C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 565432, RefRangeEnd = 565434, XrefRangeStart = 565426, XrefRangeEnd = 565432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509LookupMono.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001E6EC File Offset: 0x0001C8EC
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509LookupMono()
		{
			Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509LookupMono");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr);
			MonoBtlsX509LookupMono.NativeFieldInfoPtr_gch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, "gch");
			MonoBtlsX509LookupMono.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, "instance");
			MonoBtlsX509LookupMono.NativeFieldInfoPtr_bySubjectFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, "bySubjectFunc");
			MonoBtlsX509LookupMono.NativeFieldInfoPtr_bySubjectFuncPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, "bySubjectFuncPtr");
			MonoBtlsX509LookupMono.NativeFieldInfoPtr_lookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, "lookup");
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509LookupMonoHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663972);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_mono_btls_x509_lookup_mono_new_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663973);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_mono_btls_x509_lookup_mono_init_Private_Static_Void_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663974);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_mono_btls_x509_lookup_mono_free_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663975);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663976);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_Install_Internal_Void_MonoBtlsX509Lookup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663977);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_AddCertificate_Protected_Void_MonoBtlsX509_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663978);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_OnGetBySubject_Protected_Abstract_Virtual_New_MonoBtlsX509_MonoBtlsX509Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663979);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_OnGetBySubject_Private_Static_Int32_IntPtr_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663980);
			MonoBtlsX509LookupMono.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, 100663981);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsX509LookupMono(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0001E848 File Offset: 0x0001CA48
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x0001E870 File Offset: 0x0001CA70
		public unsafe GCHandle gch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_gch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_gch)) = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001E894 File Offset: 0x0001CA94
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0001E8BC File Offset: 0x0001CABC
		public unsafe IntPtr instance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_instance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_instance)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0001E8E0 File Offset: 0x0001CAE0
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x0001E914 File Offset: 0x0001CB14
		public unsafe MonoBtlsX509LookupMono.BySubjectFunc bySubjectFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_bySubjectFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509LookupMono.BySubjectFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_bySubjectFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0001E93C File Offset: 0x0001CB3C
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x0001E964 File Offset: 0x0001CB64
		public unsafe IntPtr bySubjectFuncPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_bySubjectFuncPtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_bySubjectFuncPtr)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0001E988 File Offset: 0x0001CB88
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x0001E9BC File Offset: 0x0001CBBC
		public unsafe MonoBtlsX509Lookup lookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_lookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509Lookup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsX509LookupMono.NativeFieldInfoPtr_lookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeFieldInfoPtr_gch;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeFieldInfoPtr_bySubjectFunc;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeFieldInfoPtr_bySubjectFuncPtr;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeFieldInfoPtr_lookup;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509LookupMonoHandle_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_lookup_mono_new_Private_Static_IntPtr_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_lookup_mono_init_Private_Static_Void_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_lookup_mono_free_Private_Static_Int32_IntPtr_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_Install_Internal_Void_MonoBtlsX509Lookup_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_AddCertificate_Protected_Void_MonoBtlsX509_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_OnGetBySubject_Protected_Abstract_Virtual_New_MonoBtlsX509_MonoBtlsX509Name_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_OnGetBySubject_Private_Static_Int32_IntPtr_IntPtr_byref_IntPtr_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_Close_Protected_Virtual_Void_0;

		// Token: 0x02000095 RID: 149
		public class BoringX509LookupMonoHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060005C4 RID: 1476 RVA: 0x0001E9E4 File Offset: 0x0001CBE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565332, XrefRangeEnd = 565334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509LookupMono.BoringX509LookupMonoHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005C5 RID: 1477 RVA: 0x0001EA3F File Offset: 0x0001CC3F
			// Note: this type is marked as 'beforefieldinit'.
			static BoringX509LookupMonoHandle()
			{
				Il2CppClassPointerStore<MonoBtlsX509LookupMono.BoringX509LookupMonoHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, "BoringX509LookupMonoHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509LookupMono.BoringX509LookupMonoHandle>.NativeClassPtr);
				MonoBtlsX509LookupMono.BoringX509LookupMonoHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono.BoringX509LookupMonoHandle>.NativeClassPtr, 100663983);
			}

			// Token: 0x060005C6 RID: 1478 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringX509LookupMonoHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000440 RID: 1088
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}

		// Token: 0x02000096 RID: 150
		public sealed class BySubjectFunc : MulticastDelegate
		{
			// Token: 0x060005C7 RID: 1479 RVA: 0x0001EA74 File Offset: 0x0001CC74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 565334, XrefRangeEnd = 565340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BySubjectFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509LookupMono.BySubjectFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.BySubjectFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C8 RID: 1480 RVA: 0x0001EAEC File Offset: 0x0001CCEC
			[CallerCount(0)]
			public unsafe int Invoke(IntPtr instance, IntPtr name, out IntPtr x509_ptr)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x509_ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509LookupMono.BySubjectFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_byref_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005C9 RID: 1481 RVA: 0x0001EB75 File Offset: 0x0001CD75
			// Note: this type is marked as 'beforefieldinit'.
			static BySubjectFunc()
			{
				Il2CppClassPointerStore<MonoBtlsX509LookupMono.BySubjectFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsX509LookupMono>.NativeClassPtr, "BySubjectFunc");
				MonoBtlsX509LookupMono.BySubjectFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono.BySubjectFunc>.NativeClassPtr, 100663984);
				MonoBtlsX509LookupMono.BySubjectFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509LookupMono.BySubjectFunc>.NativeClassPtr, 100663985);
			}

			// Token: 0x060005CA RID: 1482 RVA: 0x00003A93 File Offset: 0x00001C93
			public BySubjectFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000441 RID: 1089
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000442 RID: 1090
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_byref_IntPtr_0;
		}
	}
}
