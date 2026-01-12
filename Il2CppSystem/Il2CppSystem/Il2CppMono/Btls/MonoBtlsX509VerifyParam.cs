using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Btls
{
	// Token: 0x020000A3 RID: 163
	public class MonoBtlsX509VerifyParam : MonoBtlsObject
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00020FE0 File Offset: 0x0001F1E0
		public new unsafe MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle Handle
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 566065, RefRangeEnd = 566072, XrefRangeStart = 566062, XrefRangeEnd = 566065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509VerifyParamHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle>(intPtr3) : null;
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00021038 File Offset: 0x0001F238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566072, XrefRangeEnd = 566074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_verify_param_copy(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_copy_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0002108C File Offset: 0x0001F28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566074, XrefRangeEnd = 566076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_x509_verify_param_lookup(IntPtr name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_lookup_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000210E0 File Offset: 0x0001F2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566076, XrefRangeEnd = 566078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_verify_param_can_modify(IntPtr param)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_can_modify_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00021134 File Offset: 0x0001F334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566078, XrefRangeEnd = 566080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_verify_param_set_host(IntPtr handle, IntPtr name, int namelen)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref namelen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_set_host_Private_Static_Int32_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x000211B0 File Offset: 0x0001F3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566080, XrefRangeEnd = 566082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_x509_verify_param_set_time(IntPtr handle, long time)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_set_time_Private_Static_Int32_IntPtr_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00021218 File Offset: 0x0001F418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566082, XrefRangeEnd = 566084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_x509_verify_param_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00021260 File Offset: 0x0001F460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509VerifyParam(MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509VerifyParamHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000212C4 File Offset: 0x0001F4C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566084, XrefRangeEnd = 566101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsX509VerifyParam Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_Copy_Public_MonoBtlsX509VerifyParam_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509VerifyParam>(intPtr3) : null;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0002131C File Offset: 0x0001F51C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566104, RefRangeEnd = 566105, XrefRangeStart = 566101, XrefRangeEnd = 566104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509VerifyParam GetSslClient()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_GetSslClient_Public_Static_MonoBtlsX509VerifyParam_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509VerifyParam>(intPtr3) : null;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00021364 File Offset: 0x0001F564
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 566108, RefRangeEnd = 566109, XrefRangeStart = 566105, XrefRangeEnd = 566108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509VerifyParam GetSslServer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_GetSslServer_Public_Static_MonoBtlsX509VerifyParam_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509VerifyParam>(intPtr3) : null;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000213AC File Offset: 0x0001F5AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 566132, RefRangeEnd = 566134, XrefRangeStart = 566109, XrefRangeEnd = 566132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoBtlsX509VerifyParam Lookup(string name, bool fail = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fail;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_Lookup_Public_Static_MonoBtlsX509VerifyParam_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsX509VerifyParam>(intPtr3) : null;
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00021420 File Offset: 0x0001F620
		public unsafe bool CanModify
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566134, XrefRangeEnd = 566137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_get_CanModify_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00021470 File Offset: 0x0001F670
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 566140, RefRangeEnd = 566142, XrefRangeStart = 566137, XrefRangeEnd = 566140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WantToModify()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_WantToModify_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x000214B4 File Offset: 0x0001F6B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566142, XrefRangeEnd = 566158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHost(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_SetHost_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00021510 File Offset: 0x0001F710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566158, XrefRangeEnd = 566174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTime(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsX509VerifyParam.NativeMethodInfoPtr_SetTime_Public_Void_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00021564 File Offset: 0x0001F764
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsX509VerifyParam()
		{
			Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsX509VerifyParam");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509VerifyParamHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664053);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_copy_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664054);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_lookup_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664055);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_can_modify_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664056);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_set_host_Private_Static_Int32_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664057);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_set_time_Private_Static_Int32_IntPtr_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664058);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_mono_btls_x509_verify_param_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664059);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr__ctor_Internal_Void_BoringX509VerifyParamHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664060);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_Copy_Public_MonoBtlsX509VerifyParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664061);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_GetSslClient_Public_Static_MonoBtlsX509VerifyParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664062);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_GetSslServer_Public_Static_MonoBtlsX509VerifyParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664063);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_Lookup_Public_Static_MonoBtlsX509VerifyParam_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664064);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_get_CanModify_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664065);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_WantToModify_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664066);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_SetHost_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664067);
			MonoBtlsX509VerifyParam.NativeMethodInfoPtr_SetTime_Public_Void_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, 100664068);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsX509VerifyParam(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_BoringX509VerifyParamHandle_0;

		// Token: 0x040004BC RID: 1212
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_verify_param_copy_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_verify_param_lookup_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_verify_param_can_modify_Private_Static_Int32_IntPtr_0;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_verify_param_set_host_Private_Static_Int32_IntPtr_IntPtr_Int32_0;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_verify_param_set_time_Private_Static_Int32_IntPtr_Int64_0;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_x509_verify_param_free_Private_Static_Void_IntPtr_0;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BoringX509VerifyParamHandle_0;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_MonoBtlsX509VerifyParam_0;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeMethodInfoPtr_GetSslClient_Public_Static_MonoBtlsX509VerifyParam_0;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeMethodInfoPtr_GetSslServer_Public_Static_MonoBtlsX509VerifyParam_0;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeMethodInfoPtr_Lookup_Public_Static_MonoBtlsX509VerifyParam_String_Boolean_0;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr_get_CanModify_Public_get_Boolean_0;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeMethodInfoPtr_WantToModify_Private_Void_0;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr_SetHost_Public_Void_String_0;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeMethodInfoPtr_SetTime_Public_Void_DateTime_0;

		// Token: 0x020000A4 RID: 164
		public class BoringX509VerifyParamHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x0600064D RID: 1613 RVA: 0x000216D4 File Offset: 0x0001F8D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566060, XrefRangeEnd = 566062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600064E RID: 1614 RVA: 0x0002172F File Offset: 0x0001F92F
			// Note: this type is marked as 'beforefieldinit'.
			static BoringX509VerifyParamHandle()
			{
				Il2CppClassPointerStore<MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsX509VerifyParam>.NativeClassPtr, "BoringX509VerifyParamHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle>.NativeClassPtr);
				MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsX509VerifyParam.BoringX509VerifyParamHandle>.NativeClassPtr, 100664070);
			}

			// Token: 0x0600064F RID: 1615 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringX509VerifyParamHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004CB RID: 1227
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
