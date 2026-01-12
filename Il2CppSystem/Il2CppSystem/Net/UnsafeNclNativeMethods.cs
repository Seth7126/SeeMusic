using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security;

namespace Il2CppSystem.Net
{
	// Token: 0x020001DB RID: 475
	public static class UnsafeNclNativeMethods : Object
	{
		// Token: 0x06001B71 RID: 7025 RVA: 0x0008C82C File Offset: 0x0008AA2C
		// Note: this type is marked as 'beforefieldinit'.
		static UnsafeNclNativeMethods()
		{
			Il2CppClassPointerStore<UnsafeNclNativeMethods>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "UnsafeNclNativeMethods");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnsafeNclNativeMethods>.NativeClassPtr);
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x0000257C File Offset: 0x0000077C
		public UnsafeNclNativeMethods(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x020001DC RID: 476
		public static class HttpApi : Object
		{
			// Token: 0x06001B73 RID: 7027 RVA: 0x0008C851 File Offset: 0x0008AA51
			// Note: this type is marked as 'beforefieldinit'.
			static HttpApi()
			{
				Il2CppClassPointerStore<UnsafeNclNativeMethods.HttpApi>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnsafeNclNativeMethods>.NativeClassPtr, "HttpApi");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnsafeNclNativeMethods.HttpApi>.NativeClassPtr);
				UnsafeNclNativeMethods.HttpApi.NativeFieldInfoPtr_m_Strings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnsafeNclNativeMethods.HttpApi>.NativeClassPtr, "m_Strings");
			}

			// Token: 0x06001B74 RID: 7028 RVA: 0x0000257C File Offset: 0x0000077C
			public HttpApi(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000850 RID: 2128
			// (get) Token: 0x06001B75 RID: 7029 RVA: 0x0008C888 File Offset: 0x0008AA88
			// (set) Token: 0x06001B76 RID: 7030 RVA: 0x0008C8B3 File Offset: 0x0008AAB3
			public unsafe static Il2CppStringArray m_Strings
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnsafeNclNativeMethods.HttpApi.NativeFieldInfoPtr_m_Strings, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnsafeNclNativeMethods.HttpApi.NativeFieldInfoPtr_m_Strings, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400168A RID: 5770
			private static readonly IntPtr NativeFieldInfoPtr_m_Strings;

			// Token: 0x020001DD RID: 477
			public static class HTTP_REQUEST_HEADER_ID : Object
			{
				// Token: 0x06001B77 RID: 7031 RVA: 0x0008C8C8 File Offset: 0x0008AAC8
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 595832, RefRangeEnd = 595833, XrefRangeStart = 595828, XrefRangeEnd = 595832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static string ToString(int position)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref position;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID.NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x06001B78 RID: 7032 RVA: 0x0008C918 File Offset: 0x0008AB18
				// Note: this type is marked as 'beforefieldinit'.
				static HTTP_REQUEST_HEADER_ID()
				{
					Il2CppClassPointerStore<UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnsafeNclNativeMethods.HttpApi>.NativeClassPtr, "HTTP_REQUEST_HEADER_ID");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID>.NativeClassPtr);
					UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID.NativeFieldInfoPtr_m_Strings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID>.NativeClassPtr, "m_Strings");
					UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID.NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID>.NativeClassPtr, 100666805);
				}

				// Token: 0x06001B79 RID: 7033 RVA: 0x0000257C File Offset: 0x0000077C
				public HTTP_REQUEST_HEADER_ID(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000851 RID: 2129
				// (get) Token: 0x06001B7A RID: 7034 RVA: 0x0008C96C File Offset: 0x0008AB6C
				// (set) Token: 0x06001B7B RID: 7035 RVA: 0x0008C997 File Offset: 0x0008AB97
				public unsafe static Il2CppStringArray m_Strings
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID.NativeFieldInfoPtr_m_Strings, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UnsafeNclNativeMethods.HttpApi.HTTP_REQUEST_HEADER_ID.NativeFieldInfoPtr_m_Strings, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400168B RID: 5771
				private static readonly IntPtr NativeFieldInfoPtr_m_Strings;

				// Token: 0x0400168C RID: 5772
				private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0;
			}
		}

		// Token: 0x020001DE RID: 478
		public static class SecureStringHelper : Object
		{
			// Token: 0x06001B7C RID: 7036 RVA: 0x0008C9AC File Offset: 0x0008ABAC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 595845, RefRangeEnd = 595847, XrefRangeStart = 595833, XrefRangeEnd = 595845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static string CreateString(SecureString secureString)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(secureString);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeNclNativeMethods.SecureStringHelper.NativeMethodInfoPtr_CreateString_Internal_Static_String_SecureString_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06001B7D RID: 7037 RVA: 0x0008CA00 File Offset: 0x0008AC00
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 595852, RefRangeEnd = 595857, XrefRangeStart = 595847, XrefRangeEnd = 595852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static SecureString CreateSecureString(string plainString)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(plainString);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeNclNativeMethods.SecureStringHelper.NativeMethodInfoPtr_CreateSecureString_Internal_Static_SecureString_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecureString>(intPtr3) : null;
				}
			}

			// Token: 0x06001B7E RID: 7038 RVA: 0x0008CA60 File Offset: 0x0008AC60
			// Note: this type is marked as 'beforefieldinit'.
			static SecureStringHelper()
			{
				Il2CppClassPointerStore<UnsafeNclNativeMethods.SecureStringHelper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnsafeNclNativeMethods>.NativeClassPtr, "SecureStringHelper");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnsafeNclNativeMethods.SecureStringHelper>.NativeClassPtr);
				UnsafeNclNativeMethods.SecureStringHelper.NativeMethodInfoPtr_CreateString_Internal_Static_String_SecureString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeNclNativeMethods.SecureStringHelper>.NativeClassPtr, 100666807);
				UnsafeNclNativeMethods.SecureStringHelper.NativeMethodInfoPtr_CreateSecureString_Internal_Static_SecureString_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeNclNativeMethods.SecureStringHelper>.NativeClassPtr, 100666808);
			}

			// Token: 0x06001B7F RID: 7039 RVA: 0x0000257C File Offset: 0x0000077C
			public SecureStringHelper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400168D RID: 5773
			private static readonly IntPtr NativeMethodInfoPtr_CreateString_Internal_Static_String_SecureString_0;

			// Token: 0x0400168E RID: 5774
			private static readonly IntPtr NativeMethodInfoPtr_CreateSecureString_Internal_Static_SecureString_String_0;
		}
	}
}
