using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200015F RID: 351
	public sealed class X509ChainStatus : ValueType
	{
		// Token: 0x06001458 RID: 5208 RVA: 0x000698F8 File Offset: 0x00067AF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 587478, RefRangeEnd = 587480, XrefRangeStart = 587476, XrefRangeEnd = 587478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509ChainStatus(X509ChainStatusFlags flag)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainStatus.NativeMethodInfoPtr__ctor_Internal_Void_X509ChainStatusFlags_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x0006995C File Offset: 0x00067B5C
		// (set) Token: 0x0600145A RID: 5210 RVA: 0x000699B4 File Offset: 0x00067BB4
		public unsafe X509ChainStatusFlags Status
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainStatus.NativeMethodInfoPtr_get_Status_Public_get_X509ChainStatusFlags_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainStatus.NativeMethodInfoPtr_set_Status_Public_set_Void_X509ChainStatusFlags_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (set) Token: 0x0600145B RID: 5211 RVA: 0x00069A10 File Offset: 0x00067C10
		public unsafe string StatusInformation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainStatus.NativeMethodInfoPtr_set_StatusInformation_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00069A70 File Offset: 0x00067C70
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 587484, RefRangeEnd = 587490, XrefRangeStart = 587480, XrefRangeEnd = 587484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetInformation(X509ChainStatusFlags flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainStatus.NativeMethodInfoPtr_GetInformation_Internal_Static_String_X509ChainStatusFlags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00069AC0 File Offset: 0x00067CC0
		// Note: this type is marked as 'beforefieldinit'.
		static X509ChainStatus()
		{
			Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509ChainStatus");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr);
			X509ChainStatus.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr, "status");
			X509ChainStatus.NativeFieldInfoPtr_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr, "info");
			X509ChainStatus.NativeMethodInfoPtr__ctor_Internal_Void_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr, 100665953);
			X509ChainStatus.NativeMethodInfoPtr_get_Status_Public_get_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr, 100665954);
			X509ChainStatus.NativeMethodInfoPtr_set_Status_Public_set_Void_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr, 100665955);
			X509ChainStatus.NativeMethodInfoPtr_set_StatusInformation_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr, 100665956);
			X509ChainStatus.NativeMethodInfoPtr_GetInformation_Internal_Static_String_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr, 100665957);
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x000042F3 File Offset: 0x000024F3
		public X509ChainStatus(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x00069B7C File Offset: 0x00067D7C
		public X509ChainStatus()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509ChainStatus>.NativeClassPtr))
		{
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x00069B90 File Offset: 0x00067D90
		// (set) Token: 0x06001461 RID: 5217 RVA: 0x00069BB8 File Offset: 0x00067DB8
		public unsafe X509ChainStatusFlags status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainStatus.NativeFieldInfoPtr_status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainStatus.NativeFieldInfoPtr_status)) = value;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x00069BDC File Offset: 0x00067DDC
		// (set) Token: 0x06001463 RID: 5219 RVA: 0x00069C05 File Offset: 0x00067E05
		public unsafe string info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainStatus.NativeFieldInfoPtr_info);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainStatus.NativeFieldInfoPtr_info), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400109C RID: 4252
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x0400109D RID: 4253
		private static readonly IntPtr NativeFieldInfoPtr_info;

		// Token: 0x0400109E RID: 4254
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_X509ChainStatusFlags_0;

		// Token: 0x0400109F RID: 4255
		private static readonly IntPtr NativeMethodInfoPtr_get_Status_Public_get_X509ChainStatusFlags_0;

		// Token: 0x040010A0 RID: 4256
		private static readonly IntPtr NativeMethodInfoPtr_set_Status_Public_set_Void_X509ChainStatusFlags_0;

		// Token: 0x040010A1 RID: 4257
		private static readonly IntPtr NativeMethodInfoPtr_set_StatusInformation_Public_set_Void_String_0;

		// Token: 0x040010A2 RID: 4258
		private static readonly IntPtr NativeMethodInfoPtr_GetInformation_Internal_Static_String_X509ChainStatusFlags_0;
	}
}
