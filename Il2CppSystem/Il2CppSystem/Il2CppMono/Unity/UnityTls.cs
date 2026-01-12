using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Unity
{
	// Token: 0x0200000A RID: 10
	public static class UnityTls : Object
	{
		// Token: 0x06000044 RID: 68 RVA: 0x000035F8 File Offset: 0x000017F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560552, XrefRangeEnd = 560553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetUnityTlsInterface()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.NativeMethodInfoPtr_GetUnityTlsInterface_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000045 RID: 69 RVA: 0x0000363C File Offset: 0x0000183C
		public unsafe static bool IsSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560553, XrefRangeEnd = 560554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.NativeMethodInfoPtr_get_IsSupported_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003680 File Offset: 0x00001880
		public unsafe static UnityTls.unitytls_interface_struct NativeInterface
		{
			[CallerCount(72)]
			[CachedScanResults(RefRangeStart = 560570, RefRangeEnd = 560642, XrefRangeStart = 560554, XrefRangeEnd = 560570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.NativeMethodInfoPtr_get_NativeInterface_Public_Static_get_unitytls_interface_struct_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct>(intPtr3) : null;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000036C8 File Offset: 0x000018C8
		// Note: this type is marked as 'beforefieldinit'.
		static UnityTls()
		{
			Il2CppClassPointerStore<UnityTls>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Unity", "UnityTls");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls>.NativeClassPtr);
			UnityTls.NativeFieldInfoPtr_marshalledInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "marshalledInterface");
			UnityTls.NativeMethodInfoPtr_GetUnityTlsInterface_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, 100663335);
			UnityTls.NativeMethodInfoPtr_get_IsSupported_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, 100663336);
			UnityTls.NativeMethodInfoPtr_get_NativeInterface_Public_Static_get_unitytls_interface_struct_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, 100663337);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000257C File Offset: 0x0000077C
		public UnityTls(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003748 File Offset: 0x00001948
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00003773 File Offset: 0x00001973
		public unsafe static UnityTls.unitytls_interface_struct marshalledInterface
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityTls.NativeFieldInfoPtr_marshalledInterface, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityTls.NativeFieldInfoPtr_marshalledInterface, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_marshalledInterface;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_GetUnityTlsInterface_Private_Static_IntPtr_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSupported_Public_Static_get_Boolean_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_get_NativeInterface_Public_Static_get_unitytls_interface_struct_0;

		// Token: 0x0200000B RID: 11
		public enum unitytls_error_code : uint
		{
			// Token: 0x04000031 RID: 49
			UNITYTLS_SUCCESS,
			// Token: 0x04000032 RID: 50
			UNITYTLS_INVALID_ARGUMENT,
			// Token: 0x04000033 RID: 51
			UNITYTLS_INVALID_FORMAT,
			// Token: 0x04000034 RID: 52
			UNITYTLS_INVALID_PASSWORD,
			// Token: 0x04000035 RID: 53
			UNITYTLS_INVALID_STATE,
			// Token: 0x04000036 RID: 54
			UNITYTLS_BUFFER_OVERFLOW,
			// Token: 0x04000037 RID: 55
			UNITYTLS_OUT_OF_MEMORY,
			// Token: 0x04000038 RID: 56
			UNITYTLS_INTERNAL_ERROR,
			// Token: 0x04000039 RID: 57
			UNITYTLS_NOT_SUPPORTED,
			// Token: 0x0400003A RID: 58
			UNITYTLS_ENTROPY_SOURCE_FAILED,
			// Token: 0x0400003B RID: 59
			UNITYTLS_STREAM_CLOSED,
			// Token: 0x0400003C RID: 60
			UNITYTLS_USER_CUSTOM_ERROR_START = 1048576U,
			// Token: 0x0400003D RID: 61
			UNITYTLS_USER_WOULD_BLOCK,
			// Token: 0x0400003E RID: 62
			UNITYTLS_USER_READ_FAILED,
			// Token: 0x0400003F RID: 63
			UNITYTLS_USER_WRITE_FAILED,
			// Token: 0x04000040 RID: 64
			UNITYTLS_USER_UNKNOWN_ERROR,
			// Token: 0x04000041 RID: 65
			UNITYTLS_USER_CUSTOM_ERROR_END = 2097152U
		}

		// Token: 0x0200000C RID: 12
		[StructLayout(2)]
		public struct unitytls_errorstate
		{
			// Token: 0x0600004B RID: 75 RVA: 0x00003788 File Offset: 0x00001988
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_errorstate()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_errorstate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_errorstate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_errorstate>.NativeClassPtr);
				UnityTls.unitytls_errorstate.NativeFieldInfoPtr_magic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_errorstate>.NativeClassPtr, "magic");
				UnityTls.unitytls_errorstate.NativeFieldInfoPtr_code = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_errorstate>.NativeClassPtr, "code");
				UnityTls.unitytls_errorstate.NativeFieldInfoPtr_reserved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_errorstate>.NativeClassPtr, "reserved");
			}

			// Token: 0x0600004C RID: 76 RVA: 0x000037EF File Offset: 0x000019EF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_errorstate>.NativeClassPtr, ref this));
			}

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeFieldInfoPtr_magic;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeFieldInfoPtr_code;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeFieldInfoPtr_reserved;

			// Token: 0x04000045 RID: 69
			[FieldOffset(0)]
			public uint magic;

			// Token: 0x04000046 RID: 70
			[FieldOffset(4)]
			public UnityTls.unitytls_error_code code;

			// Token: 0x04000047 RID: 71
			[FieldOffset(8)]
			public ulong reserved;
		}

		// Token: 0x0200000D RID: 13
		[StructLayout(2)]
		public struct unitytls_key
		{
			// Token: 0x0600004D RID: 77 RVA: 0x00003801 File Offset: 0x00001A01
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_key()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_key>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_key");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_key>.NativeClassPtr);
			}

			// Token: 0x0600004E RID: 78 RVA: 0x00003821 File Offset: 0x00001A21
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_key>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200000E RID: 14
		[StructLayout(2)]
		public struct unitytls_key_ref
		{
			// Token: 0x0600004F RID: 79 RVA: 0x00003833 File Offset: 0x00001A33
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_key_ref()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_key_ref>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_key_ref");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_key_ref>.NativeClassPtr);
				UnityTls.unitytls_key_ref.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_key_ref>.NativeClassPtr, "handle");
			}

			// Token: 0x06000050 RID: 80 RVA: 0x00003867 File Offset: 0x00001A67
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_key_ref>.NativeClassPtr, ref this));
			}

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeFieldInfoPtr_handle;

			// Token: 0x04000049 RID: 73
			[FieldOffset(0)]
			public ulong handle;
		}

		// Token: 0x0200000F RID: 15
		[StructLayout(2)]
		public struct unitytls_x509_ref
		{
			// Token: 0x06000051 RID: 81 RVA: 0x00003879 File Offset: 0x00001A79
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_x509_ref()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_x509_ref>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_x509_ref");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_x509_ref>.NativeClassPtr);
				UnityTls.unitytls_x509_ref.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_x509_ref>.NativeClassPtr, "handle");
			}

			// Token: 0x06000052 RID: 82 RVA: 0x000038AD File Offset: 0x00001AAD
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_x509_ref>.NativeClassPtr, ref this));
			}

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeFieldInfoPtr_handle;

			// Token: 0x0400004B RID: 75
			[FieldOffset(0)]
			public ulong handle;
		}

		// Token: 0x02000010 RID: 16
		[StructLayout(2)]
		public struct unitytls_x509list
		{
			// Token: 0x06000053 RID: 83 RVA: 0x000038BF File Offset: 0x00001ABF
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_x509list()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_x509list>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_x509list");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_x509list>.NativeClassPtr);
			}

			// Token: 0x06000054 RID: 84 RVA: 0x000038DF File Offset: 0x00001ADF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_x509list>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000011 RID: 17
		[StructLayout(2)]
		public struct unitytls_x509list_ref
		{
			// Token: 0x06000055 RID: 85 RVA: 0x000038F1 File Offset: 0x00001AF1
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_x509list_ref()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_x509list_ref>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_x509list_ref");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_x509list_ref>.NativeClassPtr);
				UnityTls.unitytls_x509list_ref.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_x509list_ref>.NativeClassPtr, "handle");
			}

			// Token: 0x06000056 RID: 86 RVA: 0x00003925 File Offset: 0x00001B25
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_x509list_ref>.NativeClassPtr, ref this));
			}

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeFieldInfoPtr_handle;

			// Token: 0x0400004D RID: 77
			[FieldOffset(0)]
			public ulong handle;
		}

		// Token: 0x02000012 RID: 18
		[Flags]
		public enum unitytls_x509verify_result : uint
		{
			// Token: 0x0400004F RID: 79
			UNITYTLS_X509VERIFY_SUCCESS = 0U,
			// Token: 0x04000050 RID: 80
			UNITYTLS_X509VERIFY_NOT_DONE = 2147483648U,
			// Token: 0x04000051 RID: 81
			UNITYTLS_X509VERIFY_FATAL_ERROR = 4294967295U,
			// Token: 0x04000052 RID: 82
			UNITYTLS_X509VERIFY_FLAG_EXPIRED = 1U,
			// Token: 0x04000053 RID: 83
			UNITYTLS_X509VERIFY_FLAG_REVOKED = 2U,
			// Token: 0x04000054 RID: 84
			UNITYTLS_X509VERIFY_FLAG_CN_MISMATCH = 4U,
			// Token: 0x04000055 RID: 85
			UNITYTLS_X509VERIFY_FLAG_NOT_TRUSTED = 8U,
			// Token: 0x04000056 RID: 86
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR1 = 65536U,
			// Token: 0x04000057 RID: 87
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR2 = 131072U,
			// Token: 0x04000058 RID: 88
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR3 = 262144U,
			// Token: 0x04000059 RID: 89
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR4 = 524288U,
			// Token: 0x0400005A RID: 90
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR5 = 1048576U,
			// Token: 0x0400005B RID: 91
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR6 = 2097152U,
			// Token: 0x0400005C RID: 92
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR7 = 4194304U,
			// Token: 0x0400005D RID: 93
			UNITYTLS_X509VERIFY_FLAG_USER_ERROR8 = 8388608U,
			// Token: 0x0400005E RID: 94
			UNITYTLS_X509VERIFY_FLAG_UNKNOWN_ERROR = 134217728U
		}

		// Token: 0x02000013 RID: 19
		public sealed class unitytls_x509verify_callback : MulticastDelegate
		{
			// Token: 0x06000057 RID: 87 RVA: 0x00003938 File Offset: 0x00001B38
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 560411, RefRangeEnd = 560413, XrefRangeStart = 560404, XrefRangeEnd = 560411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe unitytls_x509verify_callback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_x509verify_callback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_x509verify_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x000039B0 File Offset: 0x00001BB0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnityTls.unitytls_x509verify_result Invoke(void* userData, UnityTls.unitytls_x509_ref cert, UnityTls.unitytls_x509verify_result result, UnityTls.unitytls_errorstate* errorState)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cert;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref result;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_x509verify_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_Void_unitytls_x509_ref_unitytls_x509verify_result_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00003A55 File Offset: 0x00001C55
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_x509verify_callback()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_x509verify_callback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_x509verify_callback");
				UnityTls.unitytls_x509verify_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_x509verify_callback>.NativeClassPtr, 100663338);
				UnityTls.unitytls_x509verify_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_Void_unitytls_x509_ref_unitytls_x509verify_result_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_x509verify_callback>.NativeClassPtr, 100663339);
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00003A93 File Offset: 0x00001C93
			public unitytls_x509verify_callback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_Void_unitytls_x509_ref_unitytls_x509verify_result_ptr_unitytls_errorstate_0;
		}

		// Token: 0x02000014 RID: 20
		[StructLayout(2)]
		public struct unitytls_tlsctx
		{
			// Token: 0x0600005B RID: 91 RVA: 0x00003A9C File Offset: 0x00001C9C
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_tlsctx()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_tlsctx>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_tlsctx");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx>.NativeClassPtr);
			}

			// Token: 0x0600005C RID: 92 RVA: 0x00003ABC File Offset: 0x00001CBC
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000015 RID: 21
		[StructLayout(2)]
		public struct unitytls_x509name
		{
			// Token: 0x0600005D RID: 93 RVA: 0x00003ACE File Offset: 0x00001CCE
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_x509name()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_x509name>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_x509name");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_x509name>.NativeClassPtr);
			}

			// Token: 0x0600005E RID: 94 RVA: 0x00003AEE File Offset: 0x00001CEE
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_x509name>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000016 RID: 22
		public enum unitytls_ciphersuite : uint
		{
			// Token: 0x04000062 RID: 98
			UNITYTLS_CIPHERSUITE_INVALID = 16777215U
		}

		// Token: 0x02000017 RID: 23
		public enum unitytls_protocol : uint
		{
			// Token: 0x04000064 RID: 100
			UNITYTLS_PROTOCOL_TLS_1_0,
			// Token: 0x04000065 RID: 101
			UNITYTLS_PROTOCOL_TLS_1_1,
			// Token: 0x04000066 RID: 102
			UNITYTLS_PROTOCOL_TLS_1_2,
			// Token: 0x04000067 RID: 103
			UNITYTLS_PROTOCOL_INVALID
		}

		// Token: 0x02000018 RID: 24
		[StructLayout(2)]
		public struct unitytls_tlsctx_protocolrange
		{
			// Token: 0x0600005F RID: 95 RVA: 0x00003B00 File Offset: 0x00001D00
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_tlsctx_protocolrange()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_protocolrange>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_tlsctx_protocolrange");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_protocolrange>.NativeClassPtr);
				UnityTls.unitytls_tlsctx_protocolrange.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_protocolrange>.NativeClassPtr, "min");
				UnityTls.unitytls_tlsctx_protocolrange.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_protocolrange>.NativeClassPtr, "max");
			}

			// Token: 0x06000060 RID: 96 RVA: 0x00003B53 File Offset: 0x00001D53
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_protocolrange>.NativeClassPtr, ref this));
			}

			// Token: 0x04000068 RID: 104
			private static readonly IntPtr NativeFieldInfoPtr_min;

			// Token: 0x04000069 RID: 105
			private static readonly IntPtr NativeFieldInfoPtr_max;

			// Token: 0x0400006A RID: 106
			[FieldOffset(0)]
			public UnityTls.unitytls_protocol min;

			// Token: 0x0400006B RID: 107
			[FieldOffset(4)]
			public UnityTls.unitytls_protocol max;
		}

		// Token: 0x02000019 RID: 25
		public sealed class unitytls_tlsctx_write_callback : MulticastDelegate
		{
			// Token: 0x06000061 RID: 97 RVA: 0x00003B68 File Offset: 0x00001D68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560416, XrefRangeEnd = 560423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe unitytls_tlsctx_write_callback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_write_callback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_write_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000062 RID: 98 RVA: 0x00003BE0 File Offset: 0x00001DE0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntPtr Invoke(void* userData, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_write_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000063 RID: 99 RVA: 0x00003C8A File Offset: 0x00001E8A
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_tlsctx_write_callback()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_write_callback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_tlsctx_write_callback");
				UnityTls.unitytls_tlsctx_write_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_write_callback>.NativeClassPtr, 100663340);
				UnityTls.unitytls_tlsctx_write_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_write_callback>.NativeClassPtr, 100663341);
			}

			// Token: 0x06000064 RID: 100 RVA: 0x00003A93 File Offset: 0x00001C93
			public unitytls_tlsctx_write_callback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400006D RID: 109
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
		}

		// Token: 0x0200001A RID: 26
		public sealed class unitytls_tlsctx_read_callback : MulticastDelegate
		{
			// Token: 0x06000065 RID: 101 RVA: 0x00003CC8 File Offset: 0x00001EC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe unitytls_tlsctx_read_callback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_read_callback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_read_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000066 RID: 102 RVA: 0x00003D40 File Offset: 0x00001F40
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IntPtr Invoke(void* userData, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_read_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000067 RID: 103 RVA: 0x00003DEA File Offset: 0x00001FEA
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_tlsctx_read_callback()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_read_callback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_tlsctx_read_callback");
				UnityTls.unitytls_tlsctx_read_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_read_callback>.NativeClassPtr, 100663342);
				UnityTls.unitytls_tlsctx_read_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_read_callback>.NativeClassPtr, 100663343);
			}

			// Token: 0x06000068 RID: 104 RVA: 0x00003A93 File Offset: 0x00001C93
			public unitytls_tlsctx_read_callback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400006E RID: 110
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400006F RID: 111
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
		}

		// Token: 0x0200001B RID: 27
		public sealed class unitytls_tlsctx_trace_callback : MulticastDelegate
		{
			// Token: 0x06000069 RID: 105 RVA: 0x00003E28 File Offset: 0x00002028
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560423, XrefRangeEnd = 560430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe unitytls_tlsctx_trace_callback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_trace_callback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_trace_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006A RID: 106 RVA: 0x00003EA0 File Offset: 0x000020A0
			[CallerCount(0)]
			public unsafe void Invoke(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* traceMessage, IntPtr traceMessageLen)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(traceMessage);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref traceMessageLen;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_trace_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Void_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00003F3C File Offset: 0x0000213C
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_tlsctx_trace_callback()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_trace_callback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_tlsctx_trace_callback");
				UnityTls.unitytls_tlsctx_trace_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_trace_callback>.NativeClassPtr, 100663344);
				UnityTls.unitytls_tlsctx_trace_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Void_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_trace_callback>.NativeClassPtr, 100663345);
			}

			// Token: 0x0600006C RID: 108 RVA: 0x00003A93 File Offset: 0x00001C93
			public unitytls_tlsctx_trace_callback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000070 RID: 112
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000071 RID: 113
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Void_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_0;
		}

		// Token: 0x0200001C RID: 28
		public sealed class unitytls_tlsctx_certificate_callback : MulticastDelegate
		{
			// Token: 0x0600006D RID: 109 RVA: 0x00003F7C File Offset: 0x0000217C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560430, XrefRangeEnd = 560437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe unitytls_tlsctx_certificate_callback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_certificate_callback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_certificate_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006E RID: 110 RVA: 0x00003FF4 File Offset: 0x000021F4
			[CallerCount(0)]
			public unsafe void Invoke(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cn);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cnLen;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caList);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref caListLen;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_certificate_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Void_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_x509name_IntPtr_ptr_unitytls_x509list_ref_ptr_unitytls_key_ref_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006F RID: 111 RVA: 0x00004104 File Offset: 0x00002304
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_tlsctx_certificate_callback()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_certificate_callback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_tlsctx_certificate_callback");
				UnityTls.unitytls_tlsctx_certificate_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_certificate_callback>.NativeClassPtr, 100663346);
				UnityTls.unitytls_tlsctx_certificate_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Void_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_x509name_IntPtr_ptr_unitytls_x509list_ref_ptr_unitytls_key_ref_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_certificate_callback>.NativeClassPtr, 100663347);
			}

			// Token: 0x06000070 RID: 112 RVA: 0x00003A93 File Offset: 0x00001C93
			public unitytls_tlsctx_certificate_callback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000072 RID: 114
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000073 RID: 115
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Void_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_x509name_IntPtr_ptr_unitytls_x509list_ref_ptr_unitytls_key_ref_ptr_unitytls_errorstate_0;
		}

		// Token: 0x0200001D RID: 29
		public sealed class unitytls_tlsctx_x509verify_callback : MulticastDelegate
		{
			// Token: 0x06000071 RID: 113 RVA: 0x00004144 File Offset: 0x00002344
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560437, XrefRangeEnd = 560444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe unitytls_tlsctx_x509verify_callback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_x509verify_callback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_x509verify_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000072 RID: 114 RVA: 0x000041BC File Offset: 0x000023BC
			[CallerCount(0)]
			public unsafe UnityTls.unitytls_x509verify_result Invoke(void* userData, UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chain;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_tlsctx_x509verify_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_Void_unitytls_x509list_ref_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000073 RID: 115 RVA: 0x0000424E File Offset: 0x0000244E
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_tlsctx_x509verify_callback()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_x509verify_callback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_tlsctx_x509verify_callback");
				UnityTls.unitytls_tlsctx_x509verify_callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_x509verify_callback>.NativeClassPtr, 100663348);
				UnityTls.unitytls_tlsctx_x509verify_callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_Void_unitytls_x509list_ref_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_x509verify_callback>.NativeClassPtr, 100663349);
			}

			// Token: 0x06000074 RID: 116 RVA: 0x00003A93 File Offset: 0x00001C93
			public unitytls_tlsctx_x509verify_callback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000074 RID: 116
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000075 RID: 117
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_Void_unitytls_x509list_ref_ptr_unitytls_errorstate_0;
		}

		// Token: 0x0200001E RID: 30
		public sealed class unitytls_tlsctx_callbacks : ValueType
		{
			// Token: 0x06000075 RID: 117 RVA: 0x0000428C File Offset: 0x0000248C
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_tlsctx_callbacks()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_callbacks>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_tlsctx_callbacks");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_callbacks>.NativeClassPtr);
				UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_read = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_callbacks>.NativeClassPtr, "read");
				UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_write = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_callbacks>.NativeClassPtr, "write");
				UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_callbacks>.NativeClassPtr, "data");
			}

			// Token: 0x06000076 RID: 118 RVA: 0x000042F3 File Offset: 0x000024F3
			public unitytls_tlsctx_callbacks(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000077 RID: 119 RVA: 0x000042FC File Offset: 0x000024FC
			public unitytls_tlsctx_callbacks()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_tlsctx_callbacks>.NativeClassPtr))
			{
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x06000078 RID: 120 RVA: 0x00004310 File Offset: 0x00002510
			// (set) Token: 0x06000079 RID: 121 RVA: 0x00004344 File Offset: 0x00002544
			public unsafe UnityTls.unitytls_tlsctx_read_callback read
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_read);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_tlsctx_read_callback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_read), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600007A RID: 122 RVA: 0x0000436C File Offset: 0x0000256C
			// (set) Token: 0x0600007B RID: 123 RVA: 0x000043A0 File Offset: 0x000025A0
			public unsafe UnityTls.unitytls_tlsctx_write_callback write
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_write);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_tlsctx_write_callback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_write), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600007C RID: 124 RVA: 0x000043C8 File Offset: 0x000025C8
			// (set) Token: 0x0600007D RID: 125 RVA: 0x000043FC File Offset: 0x000025FC
			public unsafe void* data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_tlsctx_callbacks.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000076 RID: 118
			private static readonly IntPtr NativeFieldInfoPtr_read;

			// Token: 0x04000077 RID: 119
			private static readonly IntPtr NativeFieldInfoPtr_write;

			// Token: 0x04000078 RID: 120
			private static readonly IntPtr NativeFieldInfoPtr_data;
		}

		// Token: 0x0200001F RID: 31
		public class unitytls_interface_struct : Object
		{
			// Token: 0x0600007E RID: 126 RVA: 0x00004424 File Offset: 0x00002624
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe unitytls_interface_struct()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600007F RID: 127 RVA: 0x00004470 File Offset: 0x00002670
			// Note: this type is marked as 'beforefieldinit'.
			static unitytls_interface_struct()
			{
				Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls>.NativeClassPtr, "unitytls_interface_struct");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr);
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_UNITYTLS_INVALID_HANDLE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "UNITYTLS_INVALID_HANDLE");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_errorstate_create = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_errorstate_create");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_errorstate_raise_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_errorstate_raise_error");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_get_ref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_key_get_ref");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_parse_der = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_key_parse_der");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_parse_pem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_key_parse_pem");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_free = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_key_free");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509_export_der = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509_export_der");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_get_ref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_get_ref");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_get_x509 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_get_x509");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_create = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_create");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_append");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append_der = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_append_der");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append_pem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_append_pem");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_free = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_free");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509verify_default_ca = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509verify_default_ca");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509verify_explicit_ca = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509verify_explicit_ca");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_create_server = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_create_server");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_create_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_create_client");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_server_require_client_authentication = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_server_require_client_authentication");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_certificate_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_set_certificate_callback");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_trace_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_set_trace_callback");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_x509verify_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_set_x509verify_callback");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_supported_ciphersuites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_set_supported_ciphersuites");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_get_ciphersuite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_get_ciphersuite");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_get_protocol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_get_protocol");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_process_handshake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_process_handshake");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_read = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_read");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_write = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_write");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_notify_close = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_notify_close");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_free = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_free");
				UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_random_generate_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_random_generate_bytes");
				UnityTls.unitytls_interface_struct.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, 100663350);
			}

			// Token: 0x06000080 RID: 128 RVA: 0x0000257C File Offset: 0x0000077C
			public unitytls_interface_struct(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000081 RID: 129 RVA: 0x00004744 File Offset: 0x00002944
			// (set) Token: 0x06000082 RID: 130 RVA: 0x0000476C File Offset: 0x0000296C
			public unsafe ulong UNITYTLS_INVALID_HANDLE
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_UNITYTLS_INVALID_HANDLE);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_UNITYTLS_INVALID_HANDLE)) = value;
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000083 RID: 131 RVA: 0x00004790 File Offset: 0x00002990
			// (set) Token: 0x06000084 RID: 132 RVA: 0x000047B8 File Offset: 0x000029B8
			public unsafe UnityTls.unitytls_tlsctx_protocolrange UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT)) = value;
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000085 RID: 133 RVA: 0x000047DC File Offset: 0x000029DC
			// (set) Token: 0x06000086 RID: 134 RVA: 0x00004810 File Offset: 0x00002A10
			public unsafe UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t unitytls_errorstate_create
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_errorstate_create);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_errorstate_create), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000087 RID: 135 RVA: 0x00004838 File Offset: 0x00002A38
			// (set) Token: 0x06000088 RID: 136 RVA: 0x0000486C File Offset: 0x00002A6C
			public unsafe UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t unitytls_errorstate_raise_error
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_errorstate_raise_error);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_errorstate_raise_error), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000089 RID: 137 RVA: 0x00004894 File Offset: 0x00002A94
			// (set) Token: 0x0600008A RID: 138 RVA: 0x000048C8 File Offset: 0x00002AC8
			public unsafe UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t unitytls_key_get_ref
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_get_ref);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_get_ref), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x0600008B RID: 139 RVA: 0x000048F0 File Offset: 0x00002AF0
			// (set) Token: 0x0600008C RID: 140 RVA: 0x00004924 File Offset: 0x00002B24
			public unsafe UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t unitytls_key_parse_der
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_parse_der);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_parse_der), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600008D RID: 141 RVA: 0x0000494C File Offset: 0x00002B4C
			// (set) Token: 0x0600008E RID: 142 RVA: 0x00004980 File Offset: 0x00002B80
			public unsafe UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t unitytls_key_parse_pem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_parse_pem);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_parse_pem), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600008F RID: 143 RVA: 0x000049A8 File Offset: 0x00002BA8
			// (set) Token: 0x06000090 RID: 144 RVA: 0x000049DC File Offset: 0x00002BDC
			public unsafe UnityTls.unitytls_interface_struct.unitytls_key_free_t unitytls_key_free
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_free);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_key_free_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_key_free), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000091 RID: 145 RVA: 0x00004A04 File Offset: 0x00002C04
			// (set) Token: 0x06000092 RID: 146 RVA: 0x00004A38 File Offset: 0x00002C38
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t unitytls_x509_export_der
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509_export_der);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509_export_der), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000093 RID: 147 RVA: 0x00004A60 File Offset: 0x00002C60
			// (set) Token: 0x06000094 RID: 148 RVA: 0x00004A94 File Offset: 0x00002C94
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t unitytls_x509list_get_ref
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_get_ref);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_get_ref), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000095 RID: 149 RVA: 0x00004ABC File Offset: 0x00002CBC
			// (set) Token: 0x06000096 RID: 150 RVA: 0x00004AF0 File Offset: 0x00002CF0
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t unitytls_x509list_get_x509
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_get_x509);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_get_x509), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000097 RID: 151 RVA: 0x00004B18 File Offset: 0x00002D18
			// (set) Token: 0x06000098 RID: 152 RVA: 0x00004B4C File Offset: 0x00002D4C
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509list_create_t unitytls_x509list_create
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_create);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509list_create_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_create), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000099 RID: 153 RVA: 0x00004B74 File Offset: 0x00002D74
			// (set) Token: 0x0600009A RID: 154 RVA: 0x00004BA8 File Offset: 0x00002DA8
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509list_append_t unitytls_x509list_append
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509list_append_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600009B RID: 155 RVA: 0x00004BD0 File Offset: 0x00002DD0
			// (set) Token: 0x0600009C RID: 156 RVA: 0x00004C04 File Offset: 0x00002E04
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t unitytls_x509list_append_der
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append_der);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append_der), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600009D RID: 157 RVA: 0x00004C2C File Offset: 0x00002E2C
			// (set) Token: 0x0600009E RID: 158 RVA: 0x00004C60 File Offset: 0x00002E60
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t unitytls_x509list_append_pem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append_pem);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_append_pem), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600009F RID: 159 RVA: 0x00004C88 File Offset: 0x00002E88
			// (set) Token: 0x060000A0 RID: 160 RVA: 0x00004CBC File Offset: 0x00002EBC
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509list_free_t unitytls_x509list_free
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_free);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509list_free_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509list_free), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004CE4 File Offset: 0x00002EE4
			// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004D18 File Offset: 0x00002F18
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t unitytls_x509verify_default_ca
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509verify_default_ca);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509verify_default_ca), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060000A3 RID: 163 RVA: 0x00004D40 File Offset: 0x00002F40
			// (set) Token: 0x060000A4 RID: 164 RVA: 0x00004D74 File Offset: 0x00002F74
			public unsafe UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t unitytls_x509verify_explicit_ca
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509verify_explicit_ca);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_x509verify_explicit_ca), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004D9C File Offset: 0x00002F9C
			// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004DD0 File Offset: 0x00002FD0
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t unitytls_tlsctx_create_server
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_create_server);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_create_server), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004DF8 File Offset: 0x00002FF8
			// (set) Token: 0x060000A8 RID: 168 RVA: 0x00004E2C File Offset: 0x0000302C
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t unitytls_tlsctx_create_client
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_create_client);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_create_client), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004E54 File Offset: 0x00003054
			// (set) Token: 0x060000AA RID: 170 RVA: 0x00004E88 File Offset: 0x00003088
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t unitytls_tlsctx_server_require_client_authentication
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_server_require_client_authentication);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_server_require_client_authentication), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x060000AB RID: 171 RVA: 0x00004EB0 File Offset: 0x000030B0
			// (set) Token: 0x060000AC RID: 172 RVA: 0x00004EE4 File Offset: 0x000030E4
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t unitytls_tlsctx_set_certificate_callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_certificate_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_certificate_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x060000AD RID: 173 RVA: 0x00004F0C File Offset: 0x0000310C
			// (set) Token: 0x060000AE RID: 174 RVA: 0x00004F40 File Offset: 0x00003140
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t unitytls_tlsctx_set_trace_callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_trace_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_trace_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x060000AF RID: 175 RVA: 0x00004F68 File Offset: 0x00003168
			// (set) Token: 0x060000B0 RID: 176 RVA: 0x00004F9C File Offset: 0x0000319C
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t unitytls_tlsctx_set_x509verify_callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_x509verify_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_x509verify_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004FC4 File Offset: 0x000031C4
			// (set) Token: 0x060000B2 RID: 178 RVA: 0x00004FF8 File Offset: 0x000031F8
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t unitytls_tlsctx_set_supported_ciphersuites
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_supported_ciphersuites);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_set_supported_ciphersuites), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060000B3 RID: 179 RVA: 0x00005020 File Offset: 0x00003220
			// (set) Token: 0x060000B4 RID: 180 RVA: 0x00005054 File Offset: 0x00003254
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t unitytls_tlsctx_get_ciphersuite
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_get_ciphersuite);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_get_ciphersuite), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000507C File Offset: 0x0000327C
			// (set) Token: 0x060000B6 RID: 182 RVA: 0x000050B0 File Offset: 0x000032B0
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t unitytls_tlsctx_get_protocol
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_get_protocol);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_get_protocol), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060000B7 RID: 183 RVA: 0x000050D8 File Offset: 0x000032D8
			// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000510C File Offset: 0x0000330C
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t unitytls_tlsctx_process_handshake
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_process_handshake);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_process_handshake), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000B9 RID: 185 RVA: 0x00005134 File Offset: 0x00003334
			// (set) Token: 0x060000BA RID: 186 RVA: 0x00005168 File Offset: 0x00003368
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t unitytls_tlsctx_read
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_read);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_read), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060000BB RID: 187 RVA: 0x00005190 File Offset: 0x00003390
			// (set) Token: 0x060000BC RID: 188 RVA: 0x000051C4 File Offset: 0x000033C4
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t unitytls_tlsctx_write
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_write);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_write), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000BD RID: 189 RVA: 0x000051EC File Offset: 0x000033EC
			// (set) Token: 0x060000BE RID: 190 RVA: 0x00005220 File Offset: 0x00003420
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t unitytls_tlsctx_notify_close
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_notify_close);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_notify_close), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000BF RID: 191 RVA: 0x00005248 File Offset: 0x00003448
			// (set) Token: 0x060000C0 RID: 192 RVA: 0x0000527C File Offset: 0x0000347C
			public unsafe UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t unitytls_tlsctx_free
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_free);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_tlsctx_free), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000C1 RID: 193 RVA: 0x000052A4 File Offset: 0x000034A4
			// (set) Token: 0x060000C2 RID: 194 RVA: 0x000052D8 File Offset: 0x000034D8
			public unsafe UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t unitytls_random_generate_bytes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_random_generate_bytes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityTls.unitytls_interface_struct.NativeFieldInfoPtr_unitytls_random_generate_bytes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000079 RID: 121
			private static readonly IntPtr NativeFieldInfoPtr_UNITYTLS_INVALID_HANDLE;

			// Token: 0x0400007A RID: 122
			private static readonly IntPtr NativeFieldInfoPtr_UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT;

			// Token: 0x0400007B RID: 123
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_errorstate_create;

			// Token: 0x0400007C RID: 124
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_errorstate_raise_error;

			// Token: 0x0400007D RID: 125
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_key_get_ref;

			// Token: 0x0400007E RID: 126
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_key_parse_der;

			// Token: 0x0400007F RID: 127
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_key_parse_pem;

			// Token: 0x04000080 RID: 128
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_key_free;

			// Token: 0x04000081 RID: 129
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509_export_der;

			// Token: 0x04000082 RID: 130
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509list_get_ref;

			// Token: 0x04000083 RID: 131
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509list_get_x509;

			// Token: 0x04000084 RID: 132
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509list_create;

			// Token: 0x04000085 RID: 133
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509list_append;

			// Token: 0x04000086 RID: 134
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509list_append_der;

			// Token: 0x04000087 RID: 135
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509list_append_pem;

			// Token: 0x04000088 RID: 136
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509list_free;

			// Token: 0x04000089 RID: 137
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509verify_default_ca;

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_x509verify_explicit_ca;

			// Token: 0x0400008B RID: 139
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_create_server;

			// Token: 0x0400008C RID: 140
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_create_client;

			// Token: 0x0400008D RID: 141
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_server_require_client_authentication;

			// Token: 0x0400008E RID: 142
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_set_certificate_callback;

			// Token: 0x0400008F RID: 143
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_set_trace_callback;

			// Token: 0x04000090 RID: 144
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_set_x509verify_callback;

			// Token: 0x04000091 RID: 145
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_set_supported_ciphersuites;

			// Token: 0x04000092 RID: 146
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_get_ciphersuite;

			// Token: 0x04000093 RID: 147
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_get_protocol;

			// Token: 0x04000094 RID: 148
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_process_handshake;

			// Token: 0x04000095 RID: 149
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_read;

			// Token: 0x04000096 RID: 150
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_write;

			// Token: 0x04000097 RID: 151
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_notify_close;

			// Token: 0x04000098 RID: 152
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_tlsctx_free;

			// Token: 0x04000099 RID: 153
			private static readonly IntPtr NativeFieldInfoPtr_unitytls_random_generate_bytes;

			// Token: 0x0400009A RID: 154
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000020 RID: 32
			public sealed class unitytls_errorstate_create_t : MulticastDelegate
			{
				// Token: 0x060000C3 RID: 195 RVA: 0x00005300 File Offset: 0x00003500
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560444, XrefRangeEnd = 560450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_errorstate_create_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000C4 RID: 196 RVA: 0x00005378 File Offset: 0x00003578
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_errorstate Invoke()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060000C5 RID: 197 RVA: 0x000053C8 File Offset: 0x000035C8
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_errorstate_create_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_errorstate_create_t");
					UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t>.NativeClassPtr, 100663351);
					UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t>.NativeClassPtr, 100663352);
				}

				// Token: 0x060000C6 RID: 198 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_errorstate_create_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x060000C7 RID: 199 RVA: 0x00005406 File Offset: 0x00003606
				public static implicit operator UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t(Func<UnityTls.unitytls_errorstate> A_0)
				{
					return DelegateSupport.ConvertDelegate<UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t>(A_0);
				}

				// Token: 0x060000C8 RID: 200 RVA: 0x0000540E File Offset: 0x0000360E
				public static UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t operator +(UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t A_0, UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t A_1)
				{
					return Delegate.Combine(A_0, A_1).Cast<UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t>();
				}

				// Token: 0x060000C9 RID: 201 RVA: 0x0000541C File Offset: 0x0000361C
				public static UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t operator -(UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t A_0, UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t A_1)
				{
					Delegate delegate2;
					Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
					if (@delegate != null)
					{
						delegate2 = @delegate.Cast<UnityTls.unitytls_interface_struct.unitytls_errorstate_create_t>();
					}
					return delegate2;
				}

				// Token: 0x0400009B RID: 155
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x0400009C RID: 156
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_errorstate_0;
			}

			// Token: 0x02000021 RID: 33
			public sealed class unitytls_errorstate_raise_error_t : MulticastDelegate
			{
				// Token: 0x060000CA RID: 202 RVA: 0x00005430 File Offset: 0x00003630
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 560457, RefRangeEnd = 560460, XrefRangeStart = 560450, XrefRangeEnd = 560457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_errorstate_raise_error_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000CB RID: 203 RVA: 0x000054A8 File Offset: 0x000036A8
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_errorstate* errorState, UnityTls.unitytls_error_code errorCode)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorCode;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_errorstate_unitytls_error_code_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000CC RID: 204 RVA: 0x00005514 File Offset: 0x00003714
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_errorstate_raise_error_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_errorstate_raise_error_t");
					UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t>.NativeClassPtr, 100663353);
					UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_errorstate_unitytls_error_code_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t>.NativeClassPtr, 100663354);
				}

				// Token: 0x060000CD RID: 205 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_errorstate_raise_error_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400009D RID: 157
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x0400009E RID: 158
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_errorstate_unitytls_error_code_0;
			}

			// Token: 0x02000022 RID: 34
			public sealed class unitytls_key_get_ref_t : MulticastDelegate
			{
				// Token: 0x060000CE RID: 206 RVA: 0x00005554 File Offset: 0x00003754
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560460, XrefRangeEnd = 560467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_key_get_ref_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000CF RID: 207 RVA: 0x000055CC File Offset: 0x000037CC
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_key_ref Invoke(UnityTls.unitytls_key* key, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_key_ref_ptr_unitytls_key_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060000D0 RID: 208 RVA: 0x0000564B File Offset: 0x0000384B
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_key_get_ref_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_key_get_ref_t");
					UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t>.NativeClassPtr, 100663355);
					UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_key_ref_ptr_unitytls_key_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t>.NativeClassPtr, 100663356);
				}

				// Token: 0x060000D1 RID: 209 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_key_get_ref_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400009F RID: 159
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000A0 RID: 160
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_key_ref_ptr_unitytls_key_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000023 RID: 35
			public sealed class unitytls_key_parse_der_t : MulticastDelegate
			{
				// Token: 0x060000D2 RID: 210 RVA: 0x0000568C File Offset: 0x0000388C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560467, XrefRangeEnd = 560474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_key_parse_der_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000D3 RID: 211 RVA: 0x00005704 File Offset: 0x00003904
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_key* Invoke(byte* buffer, IntPtr bufferLen, byte* password, IntPtr passwordLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passwordLen;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_key_ptr_Byte_IntPtr_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_key*>(intPtr3) : null;
				}

				// Token: 0x060000D4 RID: 212 RVA: 0x000057C7 File Offset: 0x000039C7
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_key_parse_der_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_key_parse_der_t");
					UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t>.NativeClassPtr, 100663357);
					UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_key_ptr_Byte_IntPtr_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t>.NativeClassPtr, 100663358);
				}

				// Token: 0x060000D5 RID: 213 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_key_parse_der_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000A1 RID: 161
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000A2 RID: 162
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_key_ptr_Byte_IntPtr_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000024 RID: 36
			public sealed class unitytls_key_parse_pem_t : MulticastDelegate
			{
				// Token: 0x060000D6 RID: 214 RVA: 0x00005808 File Offset: 0x00003A08
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_key_parse_pem_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000D7 RID: 215 RVA: 0x00005880 File Offset: 0x00003A80
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_key* Invoke(byte* buffer, IntPtr bufferLen, byte* password, IntPtr passwordLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(password);
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passwordLen;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_key_ptr_Byte_IntPtr_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_key*>(intPtr3) : null;
				}

				// Token: 0x060000D8 RID: 216 RVA: 0x00005943 File Offset: 0x00003B43
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_key_parse_pem_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_key_parse_pem_t");
					UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t>.NativeClassPtr, 100663359);
					UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_key_ptr_Byte_IntPtr_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t>.NativeClassPtr, 100663360);
				}

				// Token: 0x060000D9 RID: 217 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_key_parse_pem_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000A3 RID: 163
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000A4 RID: 164
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_key_ptr_Byte_IntPtr_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000025 RID: 37
			public sealed class unitytls_key_free_t : MulticastDelegate
			{
				// Token: 0x060000DA RID: 218 RVA: 0x00005984 File Offset: 0x00003B84
				[CallerCount(34)]
				[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_key_free_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_free_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_key_free_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000DB RID: 219 RVA: 0x000059FC File Offset: 0x00003BFC
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_key* key)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_key_free_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_key_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060000DC RID: 220 RVA: 0x00005A55 File Offset: 0x00003C55
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_key_free_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_free_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_key_free_t");
					UnityTls.unitytls_interface_struct.unitytls_key_free_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_free_t>.NativeClassPtr, 100663361);
					UnityTls.unitytls_interface_struct.unitytls_key_free_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_key_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_key_free_t>.NativeClassPtr, 100663362);
				}

				// Token: 0x060000DD RID: 221 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_key_free_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000A5 RID: 165
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000A6 RID: 166
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_key_0;
			}

			// Token: 0x02000026 RID: 38
			public sealed class unitytls_x509_export_der_t : MulticastDelegate
			{
				// Token: 0x060000DE RID: 222 RVA: 0x00005A94 File Offset: 0x00003C94
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560474, XrefRangeEnd = 560480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509_export_der_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000DF RID: 223 RVA: 0x00005B0C File Offset: 0x00003D0C
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IntPtr Invoke(UnityTls.unitytls_x509_ref cert, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref cert;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_unitytls_x509_ref_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060000E0 RID: 224 RVA: 0x00005BB1 File Offset: 0x00003DB1
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509_export_der_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509_export_der_t");
					UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t>.NativeClassPtr, 100663363);
					UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_unitytls_x509_ref_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t>.NativeClassPtr, 100663364);
				}

				// Token: 0x060000E1 RID: 225 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509_export_der_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000A7 RID: 167
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000A8 RID: 168
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_unitytls_x509_ref_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000027 RID: 39
			public sealed class unitytls_x509list_get_ref_t : MulticastDelegate
			{
				// Token: 0x060000E2 RID: 226 RVA: 0x00005BF0 File Offset: 0x00003DF0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509list_get_ref_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000E3 RID: 227 RVA: 0x00005C68 File Offset: 0x00003E68
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_x509list_ref Invoke(UnityTls.unitytls_x509list* list, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509list_ref_ptr_unitytls_x509list_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060000E4 RID: 228 RVA: 0x00005CE7 File Offset: 0x00003EE7
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509list_get_ref_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_get_ref_t");
					UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t>.NativeClassPtr, 100663365);
					UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509list_ref_ptr_unitytls_x509list_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_get_ref_t>.NativeClassPtr, 100663366);
				}

				// Token: 0x060000E5 RID: 229 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509list_get_ref_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000A9 RID: 169
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000AA RID: 170
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509list_ref_ptr_unitytls_x509list_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000028 RID: 40
			public sealed class unitytls_x509list_get_x509_t : MulticastDelegate
			{
				// Token: 0x060000E6 RID: 230 RVA: 0x00005D28 File Offset: 0x00003F28
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560480, XrefRangeEnd = 560486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509list_get_x509_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000E7 RID: 231 RVA: 0x00005DA0 File Offset: 0x00003FA0
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_x509_ref Invoke(UnityTls.unitytls_x509list_ref list, IntPtr index, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref list;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509_ref_unitytls_x509list_ref_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060000E8 RID: 232 RVA: 0x00005E2D File Offset: 0x0000402D
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509list_get_x509_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_get_x509_t");
					UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t>.NativeClassPtr, 100663367);
					UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509_ref_unitytls_x509list_ref_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t>.NativeClassPtr, 100663368);
				}

				// Token: 0x060000E9 RID: 233 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509list_get_x509_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000AB RID: 171
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000AC RID: 172
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509_ref_unitytls_x509list_ref_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000029 RID: 41
			public sealed class unitytls_x509list_create_t : MulticastDelegate
			{
				// Token: 0x060000EA RID: 234 RVA: 0x00005E6C File Offset: 0x0000406C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560486, XrefRangeEnd = 560493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509list_create_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_create_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_create_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000EB RID: 235 RVA: 0x00005EE4 File Offset: 0x000040E4
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_x509list* Invoke(UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(errorState);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_create_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_x509list_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_x509list*>(intPtr3) : null;
					}
				}

				// Token: 0x060000EC RID: 236 RVA: 0x00005F51 File Offset: 0x00004151
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509list_create_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_create_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_create_t");
					UnityTls.unitytls_interface_struct.unitytls_x509list_create_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_create_t>.NativeClassPtr, 100663369);
					UnityTls.unitytls_interface_struct.unitytls_x509list_create_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_x509list_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_create_t>.NativeClassPtr, 100663370);
				}

				// Token: 0x060000ED RID: 237 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509list_create_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000AD RID: 173
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000AE RID: 174
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_x509list_ptr_unitytls_errorstate_0;
			}

			// Token: 0x0200002A RID: 42
			public sealed class unitytls_x509list_append_t : MulticastDelegate
			{
				// Token: 0x060000EE RID: 238 RVA: 0x00005F90 File Offset: 0x00004190
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560493, XrefRangeEnd = 560500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509list_append_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_append_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_append_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000EF RID: 239 RVA: 0x00006008 File Offset: 0x00004208
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_x509list* list, UnityTls.unitytls_x509_ref cert, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cert;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_append_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_unitytls_x509_ref_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000F0 RID: 240 RVA: 0x0000608C File Offset: 0x0000428C
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509list_append_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_append_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_append_t");
					UnityTls.unitytls_interface_struct.unitytls_x509list_append_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_append_t>.NativeClassPtr, 100663371);
					UnityTls.unitytls_interface_struct.unitytls_x509list_append_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_unitytls_x509_ref_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_append_t>.NativeClassPtr, 100663372);
				}

				// Token: 0x060000F1 RID: 241 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509list_append_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000AF RID: 175
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000B0 RID: 176
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_unitytls_x509_ref_ptr_unitytls_errorstate_0;
			}

			// Token: 0x0200002B RID: 43
			public sealed class unitytls_x509list_append_der_t : MulticastDelegate
			{
				// Token: 0x060000F2 RID: 242 RVA: 0x000060CC File Offset: 0x000042CC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560500, XrefRangeEnd = 560507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509list_append_der_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000F3 RID: 243 RVA: 0x00006144 File Offset: 0x00004344
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_x509list* list, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000F4 RID: 244 RVA: 0x000061E0 File Offset: 0x000043E0
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509list_append_der_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_append_der_t");
					UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t>.NativeClassPtr, 100663373);
					UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t>.NativeClassPtr, 100663374);
				}

				// Token: 0x060000F5 RID: 245 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509list_append_der_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000B1 RID: 177
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000B2 RID: 178
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x0200002C RID: 44
			public sealed class unitytls_x509list_free_t : MulticastDelegate
			{
				// Token: 0x060000F6 RID: 246 RVA: 0x00006220 File Offset: 0x00004420
				[CallerCount(34)]
				[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509list_free_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_free_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_free_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000F7 RID: 247 RVA: 0x00006298 File Offset: 0x00004498
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_x509list* list)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509list_free_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060000F8 RID: 248 RVA: 0x000062F1 File Offset: 0x000044F1
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509list_free_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_free_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509list_free_t");
					UnityTls.unitytls_interface_struct.unitytls_x509list_free_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_free_t>.NativeClassPtr, 100663375);
					UnityTls.unitytls_interface_struct.unitytls_x509list_free_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509list_free_t>.NativeClassPtr, 100663376);
				}

				// Token: 0x060000F9 RID: 249 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509list_free_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000B3 RID: 179
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000B4 RID: 180
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_x509list_0;
			}

			// Token: 0x0200002D RID: 45
			public sealed class unitytls_x509verify_default_ca_t : MulticastDelegate
			{
				// Token: 0x060000FA RID: 250 RVA: 0x00006330 File Offset: 0x00004530
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560507, XrefRangeEnd = 560513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509verify_default_ca_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000FB RID: 251 RVA: 0x000063A8 File Offset: 0x000045A8
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_x509verify_result Invoke(UnityTls.unitytls_x509list_ref chain, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref chain;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cn);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cnLen;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cb);
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userData);
					ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_unitytls_x509list_ref_ptr_Byte_IntPtr_unitytls_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060000FC RID: 252 RVA: 0x0000647D File Offset: 0x0000467D
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509verify_default_ca_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509verify_default_ca_t");
					UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t>.NativeClassPtr, 100663377);
					UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_unitytls_x509list_ref_ptr_Byte_IntPtr_unitytls_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t>.NativeClassPtr, 100663378);
				}

				// Token: 0x060000FD RID: 253 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509verify_default_ca_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000B5 RID: 181
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000B6 RID: 182
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_unitytls_x509list_ref_ptr_Byte_IntPtr_unitytls_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0;
			}

			// Token: 0x0200002E RID: 46
			public sealed class unitytls_x509verify_explicit_ca_t : MulticastDelegate
			{
				// Token: 0x060000FE RID: 254 RVA: 0x000064BC File Offset: 0x000046BC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560513, XrefRangeEnd = 560519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_x509verify_explicit_ca_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060000FF RID: 255 RVA: 0x00006534 File Offset: 0x00004734
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_x509verify_result Invoke(UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_x509list_ref trustCA, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref chain;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trustCA;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cn);
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cnLen;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cb);
					ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userData);
					ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_unitytls_x509list_ref_unitytls_x509list_ref_ptr_Byte_IntPtr_unitytls_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000100 RID: 256 RVA: 0x0000661C File Offset: 0x0000481C
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_x509verify_explicit_ca_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_x509verify_explicit_ca_t");
					UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t>.NativeClassPtr, 100663379);
					UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_unitytls_x509list_ref_unitytls_x509list_ref_ptr_Byte_IntPtr_unitytls_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t>.NativeClassPtr, 100663380);
				}

				// Token: 0x06000101 RID: 257 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_x509verify_explicit_ca_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000B7 RID: 183
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000B8 RID: 184
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_unitytls_x509list_ref_unitytls_x509list_ref_ptr_Byte_IntPtr_unitytls_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0;
			}

			// Token: 0x0200002F RID: 47
			public sealed class unitytls_tlsctx_create_server_t : MulticastDelegate
			{
				// Token: 0x06000102 RID: 258 RVA: 0x0000665C File Offset: 0x0000485C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560519, XrefRangeEnd = 560525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_create_server_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000103 RID: 259 RVA: 0x000066D4 File Offset: 0x000048D4
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_tlsctx* Invoke(UnityTls.unitytls_tlsctx_protocolrange supportedProtocols, UnityTls.unitytls_tlsctx_callbacks callbacks, ulong certChain, ulong leafCertificateKey, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref supportedProtocols;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(callbacks));
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref certChain;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leafCertificateKey;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_tlsctx_unitytls_tlsctx_protocolrange_unitytls_tlsctx_callbacks_UInt64_UInt64_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_tlsctx*>(intPtr3) : null;
				}

				// Token: 0x06000104 RID: 260 RVA: 0x00006797 File Offset: 0x00004997
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_create_server_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_create_server_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t>.NativeClassPtr, 100663381);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_tlsctx_unitytls_tlsctx_protocolrange_unitytls_tlsctx_callbacks_UInt64_UInt64_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t>.NativeClassPtr, 100663382);
				}

				// Token: 0x06000105 RID: 261 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_create_server_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000B9 RID: 185
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000BA RID: 186
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_tlsctx_unitytls_tlsctx_protocolrange_unitytls_tlsctx_callbacks_UInt64_UInt64_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000030 RID: 48
			public sealed class unitytls_tlsctx_create_client_t : MulticastDelegate
			{
				// Token: 0x06000106 RID: 262 RVA: 0x000067D8 File Offset: 0x000049D8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560525, XrefRangeEnd = 560531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_create_client_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000107 RID: 263 RVA: 0x00006850 File Offset: 0x00004A50
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_tlsctx* Invoke(UnityTls.unitytls_tlsctx_protocolrange supportedProtocols, UnityTls.unitytls_tlsctx_callbacks callbacks, byte* cn, IntPtr cnLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref supportedProtocols;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(callbacks));
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cn);
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cnLen;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_tlsctx_unitytls_tlsctx_protocolrange_unitytls_tlsctx_callbacks_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityTls.unitytls_tlsctx*>(intPtr3) : null;
				}

				// Token: 0x06000108 RID: 264 RVA: 0x00006918 File Offset: 0x00004B18
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_create_client_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_create_client_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t>.NativeClassPtr, 100663383);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_tlsctx_unitytls_tlsctx_protocolrange_unitytls_tlsctx_callbacks_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t>.NativeClassPtr, 100663384);
				}

				// Token: 0x06000109 RID: 265 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_create_client_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000BB RID: 187
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000BC RID: 188
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_ptr_unitytls_tlsctx_unitytls_tlsctx_protocolrange_unitytls_tlsctx_callbacks_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000031 RID: 49
			public sealed class unitytls_tlsctx_server_require_client_authentication_t : MulticastDelegate
			{
				// Token: 0x0600010A RID: 266 RVA: 0x00006958 File Offset: 0x00004B58
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_server_require_client_authentication_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600010B RID: 267 RVA: 0x000069D0 File Offset: 0x00004BD0
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_x509list_ref clientAuthCAList, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clientAuthCAList;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_x509list_ref_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600010C RID: 268 RVA: 0x00006A54 File Offset: 0x00004C54
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_server_require_client_authentication_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_server_require_client_authentication_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t>.NativeClassPtr, 100663385);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_x509list_ref_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t>.NativeClassPtr, 100663386);
				}

				// Token: 0x0600010D RID: 269 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_server_require_client_authentication_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000BD RID: 189
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000BE RID: 190
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_x509list_ref_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000032 RID: 50
			public sealed class unitytls_tlsctx_set_certificate_callback_t : MulticastDelegate
			{
				// Token: 0x0600010E RID: 270 RVA: 0x00006A94 File Offset: 0x00004C94
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560531, XrefRangeEnd = 560538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_set_certificate_callback_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600010F RID: 271 RVA: 0x00006B0C File Offset: 0x00004D0C
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_certificate_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cb);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userData);
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_certificate_callback_ptr_Void_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000110 RID: 272 RVA: 0x00006BAD File Offset: 0x00004DAD
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_set_certificate_callback_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_set_certificate_callback_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t>.NativeClassPtr, 100663387);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_certificate_callback_ptr_Void_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t>.NativeClassPtr, 100663388);
				}

				// Token: 0x06000111 RID: 273 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_set_certificate_callback_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000BF RID: 191
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000C0 RID: 192
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_certificate_callback_ptr_Void_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000033 RID: 51
			public sealed class unitytls_tlsctx_set_trace_callback_t : MulticastDelegate
			{
				// Token: 0x06000112 RID: 274 RVA: 0x00006BEC File Offset: 0x00004DEC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_set_trace_callback_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000113 RID: 275 RVA: 0x00006C64 File Offset: 0x00004E64
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_trace_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cb);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userData);
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_trace_callback_ptr_Void_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000114 RID: 276 RVA: 0x00006D05 File Offset: 0x00004F05
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_set_trace_callback_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_set_trace_callback_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t>.NativeClassPtr, 100663389);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_trace_callback_ptr_Void_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t>.NativeClassPtr, 100663390);
				}

				// Token: 0x06000115 RID: 277 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_set_trace_callback_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000C1 RID: 193
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000C2 RID: 194
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_trace_callback_ptr_Void_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000034 RID: 52
			public sealed class unitytls_tlsctx_set_x509verify_callback_t : MulticastDelegate
			{
				// Token: 0x06000116 RID: 278 RVA: 0x00006D44 File Offset: 0x00004F44
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_set_x509verify_callback_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000117 RID: 279 RVA: 0x00006DBC File Offset: 0x00004FBC
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cb);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userData);
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000118 RID: 280 RVA: 0x00006E5D File Offset: 0x0000505D
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_set_x509verify_callback_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_set_x509verify_callback_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t>.NativeClassPtr, 100663391);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t>.NativeClassPtr, 100663392);
				}

				// Token: 0x06000119 RID: 281 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_set_x509verify_callback_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000C3 RID: 195
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000C4 RID: 196
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_unitytls_tlsctx_x509verify_callback_ptr_Void_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000035 RID: 53
			public sealed class unitytls_tlsctx_set_supported_ciphersuites_t : MulticastDelegate
			{
				// Token: 0x0600011A RID: 282 RVA: 0x00006E9C File Offset: 0x0000509C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_set_supported_ciphersuites_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600011B RID: 283 RVA: 0x00006F14 File Offset: 0x00005114
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_ciphersuite* supportedCiphersuites, IntPtr supportedCiphersuitesLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(supportedCiphersuites);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref supportedCiphersuitesLen;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_ptr_unitytls_ciphersuite_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600011C RID: 284 RVA: 0x00006FB0 File Offset: 0x000051B0
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_set_supported_ciphersuites_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_set_supported_ciphersuites_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t>.NativeClassPtr, 100663393);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_ptr_unitytls_ciphersuite_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t>.NativeClassPtr, 100663394);
				}

				// Token: 0x0600011D RID: 285 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_set_supported_ciphersuites_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000C5 RID: 197
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000C6 RID: 198
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_ptr_unitytls_ciphersuite_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000036 RID: 54
			public sealed class unitytls_tlsctx_get_ciphersuite_t : MulticastDelegate
			{
				// Token: 0x0600011E RID: 286 RVA: 0x00006FF0 File Offset: 0x000051F0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560538, XrefRangeEnd = 560545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_get_ciphersuite_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600011F RID: 287 RVA: 0x00007068 File Offset: 0x00005268
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_ciphersuite Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_ciphersuite_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000120 RID: 288 RVA: 0x000070E7 File Offset: 0x000052E7
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_get_ciphersuite_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_get_ciphersuite_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t>.NativeClassPtr, 100663395);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_ciphersuite_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t>.NativeClassPtr, 100663396);
				}

				// Token: 0x06000121 RID: 289 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_get_ciphersuite_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000C7 RID: 199
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000C8 RID: 200
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_ciphersuite_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000037 RID: 55
			public sealed class unitytls_tlsctx_get_protocol_t : MulticastDelegate
			{
				// Token: 0x06000122 RID: 290 RVA: 0x00007128 File Offset: 0x00005328
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_get_protocol_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000123 RID: 291 RVA: 0x000071A0 File Offset: 0x000053A0
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_protocol Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_protocol_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000124 RID: 292 RVA: 0x0000721F File Offset: 0x0000541F
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_get_protocol_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_get_protocol_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t>.NativeClassPtr, 100663397);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_protocol_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t>.NativeClassPtr, 100663398);
				}

				// Token: 0x06000125 RID: 293 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_get_protocol_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000C9 RID: 201
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000CA RID: 202
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_protocol_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000038 RID: 56
			public sealed class unitytls_tlsctx_process_handshake_t : MulticastDelegate
			{
				// Token: 0x06000126 RID: 294 RVA: 0x00007260 File Offset: 0x00005460
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_process_handshake_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000127 RID: 295 RVA: 0x000072D8 File Offset: 0x000054D8
				[CallerCount(0)]
				public unsafe UnityTls.unitytls_x509verify_result Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000128 RID: 296 RVA: 0x00007357 File Offset: 0x00005557
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_process_handshake_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_process_handshake_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t>.NativeClassPtr, 100663399);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t>.NativeClassPtr, 100663400);
				}

				// Token: 0x06000129 RID: 297 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_process_handshake_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000CB RID: 203
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000CC RID: 204
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_unitytls_x509verify_result_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0;
			}

			// Token: 0x02000039 RID: 57
			public sealed class unitytls_tlsctx_read_t : MulticastDelegate
			{
				// Token: 0x0600012A RID: 298 RVA: 0x00007398 File Offset: 0x00005598
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_read_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600012B RID: 299 RVA: 0x00007410 File Offset: 0x00005610
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IntPtr Invoke(UnityTls.unitytls_tlsctx* ctx, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600012C RID: 300 RVA: 0x000074BA File Offset: 0x000056BA
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_read_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_read_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t>.NativeClassPtr, 100663401);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t>.NativeClassPtr, 100663402);
				}

				// Token: 0x0600012D RID: 301 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_read_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000CD RID: 205
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000CE RID: 206
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x0200003A RID: 58
			public sealed class unitytls_tlsctx_write_t : MulticastDelegate
			{
				// Token: 0x0600012E RID: 302 RVA: 0x000074F8 File Offset: 0x000056F8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_write_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600012F RID: 303 RVA: 0x00007570 File Offset: 0x00005770
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IntPtr Invoke(UnityTls.unitytls_tlsctx* ctx, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000130 RID: 304 RVA: 0x0000761A File Offset: 0x0000581A
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_write_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_write_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t>.NativeClassPtr, 100663403);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t>.NativeClassPtr, 100663404);
				}

				// Token: 0x06000131 RID: 305 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_write_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000CF RID: 207
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000D0 RID: 208
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_ptr_unitytls_tlsctx_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
			}

			// Token: 0x0200003B RID: 59
			public sealed class unitytls_tlsctx_notify_close_t : MulticastDelegate
			{
				// Token: 0x06000132 RID: 306 RVA: 0x00007658 File Offset: 0x00005858
				[CallerCount(9)]
				[CachedScanResults(RefRangeStart = 540956, RefRangeEnd = 540965, XrefRangeStart = 540956, XrefRangeEnd = 540965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_notify_close_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000133 RID: 307 RVA: 0x000076D0 File Offset: 0x000058D0
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000134 RID: 308 RVA: 0x00007741 File Offset: 0x00005941
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_notify_close_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_notify_close_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t>.NativeClassPtr, 100663405);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t>.NativeClassPtr, 100663406);
				}

				// Token: 0x06000135 RID: 309 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_notify_close_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000D1 RID: 209
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000D2 RID: 210
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_ptr_unitytls_errorstate_0;
			}

			// Token: 0x0200003C RID: 60
			public sealed class unitytls_tlsctx_free_t : MulticastDelegate
			{
				// Token: 0x06000136 RID: 310 RVA: 0x00007780 File Offset: 0x00005980
				[CallerCount(34)]
				[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_tlsctx_free_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000137 RID: 311 RVA: 0x000077F8 File Offset: 0x000059F8
				[CallerCount(0)]
				public unsafe void Invoke(UnityTls.unitytls_tlsctx* ctx)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000138 RID: 312 RVA: 0x00007851 File Offset: 0x00005A51
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_tlsctx_free_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_tlsctx_free_t");
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t>.NativeClassPtr, 100663407);
					UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t>.NativeClassPtr, 100663408);
				}

				// Token: 0x06000139 RID: 313 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_tlsctx_free_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000D3 RID: 211
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000D4 RID: 212
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_unitytls_tlsctx_0;
			}

			// Token: 0x0200003D RID: 61
			public sealed class unitytls_random_generate_bytes_t : MulticastDelegate
			{
				// Token: 0x0600013A RID: 314 RVA: 0x00007890 File Offset: 0x00005A90
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560545, XrefRangeEnd = 560552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe unitytls_random_generate_bytes_t(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600013B RID: 315 RVA: 0x00007908 File Offset: 0x00005B08
				[CallerCount(0)]
				public unsafe void Invoke(byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLen;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorState);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600013C RID: 316 RVA: 0x0000798C File Offset: 0x00005B8C
				// Note: this type is marked as 'beforefieldinit'.
				static unitytls_random_generate_bytes_t()
				{
					Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct>.NativeClassPtr, "unitytls_random_generate_bytes_t");
					UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t>.NativeClassPtr, 100663409);
					UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t>.NativeClassPtr, 100663410);
				}

				// Token: 0x0600013D RID: 317 RVA: 0x00003A93 File Offset: 0x00001C93
				public unitytls_random_generate_bytes_t(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x040000D5 RID: 213
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x040000D6 RID: 214
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ptr_Byte_IntPtr_ptr_unitytls_errorstate_0;
			}
		}
	}
}
