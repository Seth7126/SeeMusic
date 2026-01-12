using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security
{
	// Token: 0x0200037A RID: 890
	public sealed class SecureString : Object
	{
		// Token: 0x06002B1F RID: 11039 RVA: 0x000F7B34 File Offset: 0x000F5D34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310403, XrefRangeEnd = 1310409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecureString()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecureString>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecureString.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x000F7B80 File Offset: 0x000F5D80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310411, RefRangeEnd = 1310412, XrefRangeStart = 1310409, XrefRangeEnd = 1310411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecureString(char* value, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecureString>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecureString.NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002B21 RID: 11041 RVA: 0x000F7BF8 File Offset: 0x000F5DF8
		public unsafe int Length
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1310412, RefRangeEnd = 1310415, XrefRangeStart = 1310412, XrefRangeEnd = 1310412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecureString.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x000F7C48 File Offset: 0x000F5E48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310415, XrefRangeEnd = 1310417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecureString.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x000F7C8C File Offset: 0x000F5E8C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 328383, RefRangeEnd = 328387, XrefRangeStart = 328383, XrefRangeEnd = 328387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Encrypt()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecureString.NativeMethodInfoPtr_Encrypt_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000F7CD0 File Offset: 0x000F5ED0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 328383, RefRangeEnd = 328387, XrefRangeStart = 328383, XrefRangeEnd = 328387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Decrypt()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecureString.NativeMethodInfoPtr_Decrypt_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000F7D14 File Offset: 0x000F5F14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310422, RefRangeEnd = 1310423, XrefRangeStart = 1310417, XrefRangeEnd = 1310422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Alloc(int length, bool realloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref realloc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecureString.NativeMethodInfoPtr_Alloc_Private_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x000F7D7C File Offset: 0x000F5F7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1310428, RefRangeEnd = 1310430, XrefRangeStart = 1310423, XrefRangeEnd = 1310428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecureString.NativeMethodInfoPtr_GetBuffer_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000F7DD4 File Offset: 0x000F5FD4
		// Note: this type is marked as 'beforefieldinit'.
		static SecureString()
		{
			Il2CppClassPointerStore<SecureString>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "SecureString");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecureString>.NativeClassPtr);
			SecureString.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecureString>.NativeClassPtr, "length");
			SecureString.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecureString>.NativeClassPtr, "disposed");
			SecureString.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecureString>.NativeClassPtr, "data");
			SecureString.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecureString>.NativeClassPtr, 100669543);
			SecureString.NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecureString>.NativeClassPtr, 100669544);
			SecureString.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecureString>.NativeClassPtr, 100669545);
			SecureString.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecureString>.NativeClassPtr, 100669546);
			SecureString.NativeMethodInfoPtr_Encrypt_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecureString>.NativeClassPtr, 100669547);
			SecureString.NativeMethodInfoPtr_Decrypt_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecureString>.NativeClassPtr, 100669548);
			SecureString.NativeMethodInfoPtr_Alloc_Private_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecureString>.NativeClassPtr, 100669549);
			SecureString.NativeMethodInfoPtr_GetBuffer_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecureString>.NativeClassPtr, 100669550);
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x0000215C File Offset: 0x0000035C
		public SecureString(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06002B29 RID: 11049 RVA: 0x000F7EE0 File Offset: 0x000F60E0
		// (set) Token: 0x06002B2A RID: 11050 RVA: 0x000F7F08 File Offset: 0x000F6108
		public unsafe int length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecureString.NativeFieldInfoPtr_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecureString.NativeFieldInfoPtr_length)) = value;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06002B2B RID: 11051 RVA: 0x000F7F2C File Offset: 0x000F612C
		// (set) Token: 0x06002B2C RID: 11052 RVA: 0x000F7F54 File Offset: 0x000F6154
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecureString.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecureString.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002B2D RID: 11053 RVA: 0x000F7F78 File Offset: 0x000F6178
		// (set) Token: 0x06002B2E RID: 11054 RVA: 0x000F7FAC File Offset: 0x000F61AC
		public unsafe Il2CppStructArray<byte> data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecureString.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecureString.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400268B RID: 9867
		private static readonly IntPtr NativeFieldInfoPtr_length;

		// Token: 0x0400268C RID: 9868
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x0400268D RID: 9869
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x0400268E RID: 9870
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400268F RID: 9871
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_Int32_0;

		// Token: 0x04002690 RID: 9872
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x04002691 RID: 9873
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04002692 RID: 9874
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Private_Void_0;

		// Token: 0x04002693 RID: 9875
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Private_Void_0;

		// Token: 0x04002694 RID: 9876
		private static readonly IntPtr NativeMethodInfoPtr_Alloc_Private_Void_Int32_Boolean_0;

		// Token: 0x04002695 RID: 9877
		private static readonly IntPtr NativeMethodInfoPtr_GetBuffer_Internal_Il2CppStructArray_1_Byte_0;
	}
}
