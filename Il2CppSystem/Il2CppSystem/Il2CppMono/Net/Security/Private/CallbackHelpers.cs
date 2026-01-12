using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Interface;
using Il2CppSystem;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Net.Security.Private
{
	// Token: 0x02000062 RID: 98
	public static class CallbackHelpers : Object
	{
		// Token: 0x060003AF RID: 943 RVA: 0x00013A34 File Offset: 0x00011C34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 562628, RefRangeEnd = 562630, XrefRangeStart = 562617, XrefRangeEnd = 562628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoRemoteCertificateValidationCallback PublicToMono(RemoteCertificateValidationCallback callback)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackHelpers.NativeMethodInfoPtr_PublicToMono_Internal_Static_MonoRemoteCertificateValidationCallback_RemoteCertificateValidationCallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoRemoteCertificateValidationCallback>(intPtr3) : null;
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00013A94 File Offset: 0x00011C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562630, XrefRangeEnd = 562641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LocalCertSelectionCallback MonoToInternal(MonoLocalCertificateSelectionCallback callback)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackHelpers.NativeMethodInfoPtr_MonoToInternal_Internal_Static_LocalCertSelectionCallback_MonoLocalCertificateSelectionCallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalCertSelectionCallback>(intPtr3) : null;
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00013AF4 File Offset: 0x00011CF4
		// Note: this type is marked as 'beforefieldinit'.
		static CallbackHelpers()
		{
			Il2CppClassPointerStore<CallbackHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security.Private", "CallbackHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallbackHelpers>.NativeClassPtr);
			CallbackHelpers.NativeMethodInfoPtr_PublicToMono_Internal_Static_MonoRemoteCertificateValidationCallback_RemoteCertificateValidationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackHelpers>.NativeClassPtr, 100663663);
			CallbackHelpers.NativeMethodInfoPtr_MonoToInternal_Internal_Static_LocalCertSelectionCallback_MonoLocalCertificateSelectionCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackHelpers>.NativeClassPtr, 100663664);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000257C File Offset: 0x0000077C
		public CallbackHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeMethodInfoPtr_PublicToMono_Internal_Static_MonoRemoteCertificateValidationCallback_RemoteCertificateValidationCallback_0;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeMethodInfoPtr_MonoToInternal_Internal_Static_LocalCertSelectionCallback_MonoLocalCertificateSelectionCallback_0;

		// Token: 0x02000063 RID: 99
		[ObfuscatedName("Mono.Net.Security.Private.CallbackHelpers/<>c__DisplayClass0_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedRecaUnique : Object
		{
			// Token: 0x060003B3 RID: 947 RVA: 0x00013B4C File Offset: 0x00011D4C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedRecaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003B4 RID: 948 RVA: 0x00013B98 File Offset: 0x00011D98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562616, XrefRangeEnd = 562617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _PublicToMono_b__0(string h, X509Certificate c, X509Chain ch, MonoSslPolicyErrors e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(h);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ch);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref e;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique.NativeMethodInfoPtr__PublicToMono_b__0_Internal_Boolean_String_X509Certificate_X509Chain_MonoSslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003B5 RID: 949 RVA: 0x00013C44 File Offset: 0x00011E44
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedRecaUnique()
			{
				Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CallbackHelpers>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique>.NativeClassPtr);
				CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique>.NativeClassPtr, "callback");
				CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique>.NativeClassPtr, 100663665);
				CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique.NativeMethodInfoPtr__PublicToMono_b__0_Internal_Boolean_String_X509Certificate_X509Chain_MonoSslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique>.NativeClassPtr, 100663666);
			}

			// Token: 0x060003B6 RID: 950 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedRecaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x060003B7 RID: 951 RVA: 0x00013CAC File Offset: 0x00011EAC
			// (set) Token: 0x060003B8 RID: 952 RVA: 0x00013CE0 File Offset: 0x00011EE0
			public unsafe RemoteCertificateValidationCallback callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RemoteCertificateValidationCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedRecaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400027B RID: 635
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x0400027C RID: 636
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400027D RID: 637
			private static readonly IntPtr NativeMethodInfoPtr__PublicToMono_b__0_Internal_Boolean_String_X509Certificate_X509Chain_MonoSslPolicyErrors_0;
		}

		// Token: 0x02000064 RID: 100
		[ObfuscatedName("Mono.Net.Security.Private.CallbackHelpers/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMocaUnique : Object
		{
			// Token: 0x060003B9 RID: 953 RVA: 0x00013D08 File Offset: 0x00011F08
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMocaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003BA RID: 954 RVA: 0x00013D54 File Offset: 0x00011F54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe X509Certificate _MonoToInternal_b__0(string t, X509CertificateCollection lc, X509Certificate rc, Il2CppStringArray ai)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(t);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lc);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rc);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ai);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique.NativeMethodInfoPtr__MonoToInternal_b__0_Internal_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}

			// Token: 0x060003BB RID: 955 RVA: 0x00013E0C File Offset: 0x0001200C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMocaUnique()
			{
				Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CallbackHelpers>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique>.NativeClassPtr);
				CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique>.NativeClassPtr, "callback");
				CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique>.NativeClassPtr, 100663667);
				CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique.NativeMethodInfoPtr__MonoToInternal_b__0_Internal_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique>.NativeClassPtr, 100663668);
			}

			// Token: 0x060003BC RID: 956 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedMocaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x060003BD RID: 957 RVA: 0x00013E74 File Offset: 0x00012074
			// (set) Token: 0x060003BE RID: 958 RVA: 0x00013EA8 File Offset: 0x000120A8
			public unsafe MonoLocalCertificateSelectionCallback callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoLocalCertificateSelectionCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallbackHelpers.ObjectCompilerGeneratedNPrivateSealedMocaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400027E RID: 638
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x0400027F RID: 639
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000280 RID: 640
			private static readonly IntPtr NativeMethodInfoPtr__MonoToInternal_b__0_Internal_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0;
		}
	}
}
