using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.X509;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000164 RID: 356
	public static class X509Helper2 : Object
	{
		// Token: 0x06001493 RID: 5267 RVA: 0x0006AB4C File Offset: 0x00068D4C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 587747, RefRangeEnd = 587753, XrefRangeStart = 587743, XrefRangeEnd = 587747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509Certificate GetMonoCertificate(X509Certificate2 certificate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper2.NativeMethodInfoPtr_GetMonoCertificate_Internal_Static_X509Certificate_X509Certificate2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x0006ABAC File Offset: 0x00068DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587753, XrefRangeEnd = 587757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509ChainImpl CreateChainImpl(bool useMachineContext)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref useMachineContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper2.NativeMethodInfoPtr_CreateChainImpl_Internal_Static_X509ChainImpl_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509ChainImpl>(intPtr3) : null;
			}
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x0006AC08 File Offset: 0x00068E08
		[CallerCount(0)]
		public unsafe static bool IsValid(X509ChainImpl impl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(impl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper2.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_X509ChainImpl_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x0006AC60 File Offset: 0x00068E60
		[CallerCount(0)]
		public unsafe static void ThrowIfContextInvalid(X509ChainImpl impl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(impl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper2.NativeMethodInfoPtr_ThrowIfContextInvalid_Internal_Static_Void_X509ChainImpl_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x0006ACAC File Offset: 0x00068EAC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 587764, RefRangeEnd = 587770, XrefRangeStart = 587757, XrefRangeEnd = 587764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetInvalidChainContextException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Helper2.NativeMethodInfoPtr_GetInvalidChainContextException_Internal_Static_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0006ACF4 File Offset: 0x00068EF4
		// Note: this type is marked as 'beforefieldinit'.
		static X509Helper2()
		{
			Il2CppClassPointerStore<X509Helper2>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509Helper2");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Helper2>.NativeClassPtr);
			X509Helper2.NativeMethodInfoPtr_GetMonoCertificate_Internal_Static_X509Certificate_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper2>.NativeClassPtr, 100665986);
			X509Helper2.NativeMethodInfoPtr_CreateChainImpl_Internal_Static_X509ChainImpl_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper2>.NativeClassPtr, 100665987);
			X509Helper2.NativeMethodInfoPtr_IsValid_Public_Static_Boolean_X509ChainImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper2>.NativeClassPtr, 100665988);
			X509Helper2.NativeMethodInfoPtr_ThrowIfContextInvalid_Internal_Static_Void_X509ChainImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper2>.NativeClassPtr, 100665989);
			X509Helper2.NativeMethodInfoPtr_GetInvalidChainContextException_Internal_Static_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Helper2>.NativeClassPtr, 100665990);
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x0000257C File Offset: 0x0000077C
		public X509Helper2(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010C4 RID: 4292
		private static readonly IntPtr NativeMethodInfoPtr_GetMonoCertificate_Internal_Static_X509Certificate_X509Certificate2_0;

		// Token: 0x040010C5 RID: 4293
		private static readonly IntPtr NativeMethodInfoPtr_CreateChainImpl_Internal_Static_X509ChainImpl_Boolean_0;

		// Token: 0x040010C6 RID: 4294
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Static_Boolean_X509ChainImpl_0;

		// Token: 0x040010C7 RID: 4295
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfContextInvalid_Internal_Static_Void_X509ChainImpl_0;

		// Token: 0x040010C8 RID: 4296
		private static readonly IntPtr NativeMethodInfoPtr_GetInvalidChainContextException_Internal_Static_Exception_0;
	}
}
