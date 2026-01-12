using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x0200003B RID: 59
	public class ValidationResult : Object
	{
		// Token: 0x060002DB RID: 731 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1106313, RefRangeEnd = 1106314, XrefRangeStart = 1106312, XrefRangeEnd = 1106313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationResult(bool trusted, bool user_denied, int error_code, Nullable<MonoSslPolicyErrors> policy_errors)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trusted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref user_denied;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref error_code;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(policy_errors);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationResult.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Nullable_1_MonoSslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000F780 File Offset: 0x0000D980
		public unsafe bool Trusted
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationResult.NativeMethodInfoPtr_get_Trusted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000F7D0 File Offset: 0x0000D9D0
		public unsafe bool UserDenied
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationResult.NativeMethodInfoPtr_get_UserDenied_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000F820 File Offset: 0x0000DA20
		// Note: this type is marked as 'beforefieldinit'.
		static ValidationResult()
		{
			Il2CppClassPointerStore<ValidationResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Interface", "ValidationResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr);
			ValidationResult.NativeFieldInfoPtr_trusted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr, "trusted");
			ValidationResult.NativeFieldInfoPtr_user_denied = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr, "user_denied");
			ValidationResult.NativeFieldInfoPtr_error_code = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr, "error_code");
			ValidationResult.NativeFieldInfoPtr_policy_errors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr, "policy_errors");
			ValidationResult.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Nullable_1_MonoSslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr, 100663620);
			ValidationResult.NativeMethodInfoPtr_get_Trusted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr, 100663621);
			ValidationResult.NativeMethodInfoPtr_get_UserDenied_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationResult>.NativeClassPtr, 100663622);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00002190 File Offset: 0x00000390
		public ValidationResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000F8DC File Offset: 0x0000DADC
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000F904 File Offset: 0x0000DB04
		public unsafe bool trusted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationResult.NativeFieldInfoPtr_trusted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationResult.NativeFieldInfoPtr_trusted)) = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000F928 File Offset: 0x0000DB28
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000F950 File Offset: 0x0000DB50
		public unsafe bool user_denied
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationResult.NativeFieldInfoPtr_user_denied);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationResult.NativeFieldInfoPtr_user_denied)) = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000F974 File Offset: 0x0000DB74
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x0000F99C File Offset: 0x0000DB9C
		public unsafe int error_code
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationResult.NativeFieldInfoPtr_error_code);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationResult.NativeFieldInfoPtr_error_code)) = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000F9C0 File Offset: 0x0000DBC0
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x0000F9F4 File Offset: 0x0000DBF4
		public unsafe Nullable<MonoSslPolicyErrors> policy_errors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationResult.NativeFieldInfoPtr_policy_errors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<MonoSslPolicyErrors>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationResult.NativeFieldInfoPtr_policy_errors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeFieldInfoPtr_trusted;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeFieldInfoPtr_user_denied;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeFieldInfoPtr_error_code;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeFieldInfoPtr_policy_errors;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Int32_Nullable_1_MonoSslPolicyErrors_0;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr_get_Trusted_Public_get_Boolean_0;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeMethodInfoPtr_get_UserDenied_Public_get_Boolean_0;
	}
}
