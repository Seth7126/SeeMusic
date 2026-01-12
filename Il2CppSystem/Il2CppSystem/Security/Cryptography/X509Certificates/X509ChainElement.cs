using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000159 RID: 345
	public class X509ChainElement : Object
	{
		// Token: 0x060013B9 RID: 5049 RVA: 0x00066574 File Offset: 0x00064774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586630, XrefRangeEnd = 586635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509ChainElement(X509Certificate2 certificate)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainElement.NativeMethodInfoPtr__ctor_Internal_Void_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x000665D8 File Offset: 0x000647D8
		public unsafe X509Certificate2 Certificate
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainElement.NativeMethodInfoPtr_get_Certificate_Public_get_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2>(intPtr3) : null;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x00066630 File Offset: 0x00064830
		public unsafe Il2CppReferenceArray<X509ChainStatus> ChainElementStatus
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainElement.NativeMethodInfoPtr_get_ChainElementStatus_Public_get_Il2CppReferenceArray_1_X509ChainStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<X509ChainStatus>>(intPtr3) : null;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x00066688 File Offset: 0x00064888
		// (set) Token: 0x060013BD RID: 5053 RVA: 0x000666D8 File Offset: 0x000648D8
		public unsafe X509ChainStatusFlags StatusFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainElement.NativeMethodInfoPtr_get_StatusFlags_Internal_get_X509ChainStatusFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainElement.NativeMethodInfoPtr_set_StatusFlags_Internal_set_Void_X509ChainStatusFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0006672C File Offset: 0x0006492C
		[CallerCount(0)]
		public unsafe int Count(X509ChainStatusFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainElement.NativeMethodInfoPtr_Count_Private_Int32_X509ChainStatusFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x00066790 File Offset: 0x00064990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 586635, XrefRangeEnd = 586637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(Il2CppReferenceArray<X509ChainStatus> status, ref int position, X509ChainStatusFlags flags, X509ChainStatusFlags mask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(status);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainElement.NativeMethodInfoPtr_Set_Private_Void_Il2CppReferenceArray_1_X509ChainStatus_byref_Int32_X509ChainStatusFlags_X509ChainStatusFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x00066824 File Offset: 0x00064A24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 586761, RefRangeEnd = 586763, XrefRangeStart = 586637, XrefRangeEnd = 586761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UncompressFlags()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509ChainElement.NativeMethodInfoPtr_UncompressFlags_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x00066868 File Offset: 0x00064A68
		// Note: this type is marked as 'beforefieldinit'.
		static X509ChainElement()
		{
			Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509ChainElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr);
			X509ChainElement.NativeFieldInfoPtr_certificate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, "certificate");
			X509ChainElement.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, "status");
			X509ChainElement.NativeFieldInfoPtr_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, "info");
			X509ChainElement.NativeFieldInfoPtr_compressed_status_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, "compressed_status_flags");
			X509ChainElement.NativeMethodInfoPtr__ctor_Internal_Void_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, 100665867);
			X509ChainElement.NativeMethodInfoPtr_get_Certificate_Public_get_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, 100665868);
			X509ChainElement.NativeMethodInfoPtr_get_ChainElementStatus_Public_get_Il2CppReferenceArray_1_X509ChainStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, 100665869);
			X509ChainElement.NativeMethodInfoPtr_get_StatusFlags_Internal_get_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, 100665870);
			X509ChainElement.NativeMethodInfoPtr_set_StatusFlags_Internal_set_Void_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, 100665871);
			X509ChainElement.NativeMethodInfoPtr_Count_Private_Int32_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, 100665872);
			X509ChainElement.NativeMethodInfoPtr_Set_Private_Void_Il2CppReferenceArray_1_X509ChainStatus_byref_Int32_X509ChainStatusFlags_X509ChainStatusFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, 100665873);
			X509ChainElement.NativeMethodInfoPtr_UncompressFlags_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509ChainElement>.NativeClassPtr, 100665874);
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x0000257C File Offset: 0x0000077C
		public X509ChainElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00066988 File Offset: 0x00064B88
		// (set) Token: 0x060013C4 RID: 5060 RVA: 0x000669BC File Offset: 0x00064BBC
		public unsafe X509Certificate2 certificate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainElement.NativeFieldInfoPtr_certificate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Certificate2>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainElement.NativeFieldInfoPtr_certificate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x000669E4 File Offset: 0x00064BE4
		// (set) Token: 0x060013C6 RID: 5062 RVA: 0x00066A18 File Offset: 0x00064C18
		public unsafe Il2CppReferenceArray<X509ChainStatus> status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainElement.NativeFieldInfoPtr_status);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<X509ChainStatus>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainElement.NativeFieldInfoPtr_status), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060013C7 RID: 5063 RVA: 0x00066A40 File Offset: 0x00064C40
		// (set) Token: 0x060013C8 RID: 5064 RVA: 0x00066A69 File Offset: 0x00064C69
		public unsafe string info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainElement.NativeFieldInfoPtr_info);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainElement.NativeFieldInfoPtr_info), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060013C9 RID: 5065 RVA: 0x00066A90 File Offset: 0x00064C90
		// (set) Token: 0x060013CA RID: 5066 RVA: 0x00066AB8 File Offset: 0x00064CB8
		public unsafe X509ChainStatusFlags compressed_status_flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainElement.NativeFieldInfoPtr_compressed_status_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509ChainElement.NativeFieldInfoPtr_compressed_status_flags)) = value;
			}
		}

		// Token: 0x04001028 RID: 4136
		private static readonly IntPtr NativeFieldInfoPtr_certificate;

		// Token: 0x04001029 RID: 4137
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x0400102A RID: 4138
		private static readonly IntPtr NativeFieldInfoPtr_info;

		// Token: 0x0400102B RID: 4139
		private static readonly IntPtr NativeFieldInfoPtr_compressed_status_flags;

		// Token: 0x0400102C RID: 4140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_X509Certificate2_0;

		// Token: 0x0400102D RID: 4141
		private static readonly IntPtr NativeMethodInfoPtr_get_Certificate_Public_get_X509Certificate2_0;

		// Token: 0x0400102E RID: 4142
		private static readonly IntPtr NativeMethodInfoPtr_get_ChainElementStatus_Public_get_Il2CppReferenceArray_1_X509ChainStatus_0;

		// Token: 0x0400102F RID: 4143
		private static readonly IntPtr NativeMethodInfoPtr_get_StatusFlags_Internal_get_X509ChainStatusFlags_0;

		// Token: 0x04001030 RID: 4144
		private static readonly IntPtr NativeMethodInfoPtr_set_StatusFlags_Internal_set_Void_X509ChainStatusFlags_0;

		// Token: 0x04001031 RID: 4145
		private static readonly IntPtr NativeMethodInfoPtr_Count_Private_Int32_X509ChainStatusFlags_0;

		// Token: 0x04001032 RID: 4146
		private static readonly IntPtr NativeMethodInfoPtr_Set_Private_Void_Il2CppReferenceArray_1_X509ChainStatus_byref_Int32_X509ChainStatusFlags_X509ChainStatusFlags_0;

		// Token: 0x04001033 RID: 4147
		private static readonly IntPtr NativeMethodInfoPtr_UncompressFlags_Internal_Void_0;
	}
}
