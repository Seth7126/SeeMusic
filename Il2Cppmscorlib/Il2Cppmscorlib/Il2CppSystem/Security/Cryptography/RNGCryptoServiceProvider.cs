using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003D9 RID: 985
	public sealed class RNGCryptoServiceProvider : RandomNumberGenerator
	{
		// Token: 0x0600301A RID: 12314 RVA: 0x0010ED7C File Offset: 0x0010CF7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1315457, RefRangeEnd = 1315459, XrefRangeStart = 1315449, XrefRangeEnd = 1315457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RNGCryptoServiceProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x0010EDC8 File Offset: 0x0010CFC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1315462, RefRangeEnd = 1315464, XrefRangeStart = 1315459, XrefRangeEnd = 1315462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Check()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr_Check_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600301C RID: 12316 RVA: 0x0010EE0C File Offset: 0x0010D00C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RngOpen()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr_RngOpen_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x0010EE50 File Offset: 0x0010D050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315464, XrefRangeEnd = 1315465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr RngInitialize(byte* seed, IntPtr seed_length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seed);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seed_length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr_RngInitialize_Private_Static_IntPtr_ptr_Byte_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x0010EEBC File Offset: 0x0010D0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315465, XrefRangeEnd = 1315466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr RngGetBytes(IntPtr handle, byte* data, IntPtr data_length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data_length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr_RngGetBytes_Private_Static_IntPtr_IntPtr_ptr_Byte_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x0010EF3C File Offset: 0x0010D13C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315466, XrefRangeEnd = 1315467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RngClose(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr_RngClose_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x0010EF84 File Offset: 0x0010D184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315467, XrefRangeEnd = 1315487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetBytes(Il2CppStructArray<byte> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr_GetBytes_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x0010EFE0 File Offset: 0x0010D1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315487, XrefRangeEnd = 1315498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x0010F024 File Offset: 0x0010D224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315498, XrefRangeEnd = 1315499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RNGCryptoServiceProvider.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x0010F078 File Offset: 0x0010D278
		// Note: this type is marked as 'beforefieldinit'.
		static RNGCryptoServiceProvider()
		{
			Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RNGCryptoServiceProvider");
			RNGCryptoServiceProvider.NativeFieldInfoPtr__lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, "_lock");
			RNGCryptoServiceProvider.NativeFieldInfoPtr__handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, "_handle");
			RNGCryptoServiceProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670072);
			RNGCryptoServiceProvider.NativeMethodInfoPtr_Check_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670073);
			RNGCryptoServiceProvider.NativeMethodInfoPtr_RngOpen_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670074);
			RNGCryptoServiceProvider.NativeMethodInfoPtr_RngInitialize_Private_Static_IntPtr_ptr_Byte_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670075);
			RNGCryptoServiceProvider.NativeMethodInfoPtr_RngGetBytes_Private_Static_IntPtr_IntPtr_ptr_Byte_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670076);
			RNGCryptoServiceProvider.NativeMethodInfoPtr_RngClose_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670077);
			RNGCryptoServiceProvider.NativeMethodInfoPtr_GetBytes_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670078);
			RNGCryptoServiceProvider.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670079);
			RNGCryptoServiceProvider.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RNGCryptoServiceProvider>.NativeClassPtr, 100670080);
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x0010F17A File Offset: 0x0010D37A
		public RNGCryptoServiceProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06003025 RID: 12325 RVA: 0x0010F184 File Offset: 0x0010D384
		// (set) Token: 0x06003026 RID: 12326 RVA: 0x0010F1AF File Offset: 0x0010D3AF
		public unsafe static Object _lock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RNGCryptoServiceProvider.NativeFieldInfoPtr__lock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RNGCryptoServiceProvider.NativeFieldInfoPtr__lock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06003027 RID: 12327 RVA: 0x0010F1C4 File Offset: 0x0010D3C4
		// (set) Token: 0x06003028 RID: 12328 RVA: 0x0010F1EC File Offset: 0x0010D3EC
		public unsafe IntPtr _handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RNGCryptoServiceProvider.NativeFieldInfoPtr__handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RNGCryptoServiceProvider.NativeFieldInfoPtr__handle)) = value;
			}
		}

		// Token: 0x040029E4 RID: 10724
		private static readonly IntPtr NativeFieldInfoPtr__lock;

		// Token: 0x040029E5 RID: 10725
		private static readonly IntPtr NativeFieldInfoPtr__handle;

		// Token: 0x040029E6 RID: 10726
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040029E7 RID: 10727
		private static readonly IntPtr NativeMethodInfoPtr_Check_Private_Void_0;

		// Token: 0x040029E8 RID: 10728
		private static readonly IntPtr NativeMethodInfoPtr_RngOpen_Private_Static_Boolean_0;

		// Token: 0x040029E9 RID: 10729
		private static readonly IntPtr NativeMethodInfoPtr_RngInitialize_Private_Static_IntPtr_ptr_Byte_IntPtr_0;

		// Token: 0x040029EA RID: 10730
		private static readonly IntPtr NativeMethodInfoPtr_RngGetBytes_Private_Static_IntPtr_IntPtr_ptr_Byte_IntPtr_0;

		// Token: 0x040029EB RID: 10731
		private static readonly IntPtr NativeMethodInfoPtr_RngClose_Private_Static_Void_IntPtr_0;

		// Token: 0x040029EC RID: 10732
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040029ED RID: 10733
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040029EE RID: 10734
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;
	}
}
