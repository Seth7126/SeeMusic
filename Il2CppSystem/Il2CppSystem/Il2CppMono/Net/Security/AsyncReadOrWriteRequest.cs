using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono.Net.Security
{
	// Token: 0x0200004C RID: 76
	public class AsyncReadOrWriteRequest : AsyncProtocolRequest
	{
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000BEE0 File Offset: 0x0000A0E0
		public unsafe BufferOffsetSize UserBuffer
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncReadOrWriteRequest.NativeMethodInfoPtr_get_UserBuffer_Protected_get_BufferOffsetSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr3) : null;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000BF38 File Offset: 0x0000A138
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000BF88 File Offset: 0x0000A188
		public unsafe int CurrentSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncReadOrWriteRequest.NativeMethodInfoPtr_get_CurrentSize_Protected_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncReadOrWriteRequest.NativeMethodInfoPtr_set_CurrentSize_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000BFDC File Offset: 0x0000A1DC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 561403, RefRangeEnd = 561409, XrefRangeStart = 561396, XrefRangeEnd = 561403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncReadOrWriteRequest(MobileAuthenticatedStream parent, bool sync, Il2CppStructArray<byte> buffer, int offset, int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sync;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncReadOrWriteRequest.NativeMethodInfoPtr__ctor_Public_Void_MobileAuthenticatedStream_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000C090 File Offset: 0x0000A290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561409, XrefRangeEnd = 561414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsyncReadOrWriteRequest.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000C0E8 File Offset: 0x0000A2E8
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncReadOrWriteRequest()
		{
			Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "AsyncReadOrWriteRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr);
			AsyncReadOrWriteRequest.NativeFieldInfoPtr_field_Private_BufferOffsetSize_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr, "<UserBuffer>k__BackingField");
			AsyncReadOrWriteRequest.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr, "<CurrentSize>k__BackingField");
			AsyncReadOrWriteRequest.NativeMethodInfoPtr_get_UserBuffer_Protected_get_BufferOffsetSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr, 100663496);
			AsyncReadOrWriteRequest.NativeMethodInfoPtr_get_CurrentSize_Protected_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr, 100663497);
			AsyncReadOrWriteRequest.NativeMethodInfoPtr_set_CurrentSize_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr, 100663498);
			AsyncReadOrWriteRequest.NativeMethodInfoPtr__ctor_Public_Void_MobileAuthenticatedStream_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr, 100663499);
			AsyncReadOrWriteRequest.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncReadOrWriteRequest>.NativeClassPtr, 100663500);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000BED4 File Offset: 0x0000A0D4
		public AsyncReadOrWriteRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000C1A4 File Offset: 0x0000A3A4
		// (set) Token: 0x0600022A RID: 554 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
		public unsafe BufferOffsetSize field_Private_BufferOffsetSize_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadOrWriteRequest.NativeFieldInfoPtr_field_Private_BufferOffsetSize_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BufferOffsetSize>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadOrWriteRequest.NativeFieldInfoPtr_field_Private_BufferOffsetSize_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000C200 File Offset: 0x0000A400
		// (set) Token: 0x0600022C RID: 556 RVA: 0x0000C228 File Offset: 0x0000A428
		public new unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadOrWriteRequest.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncReadOrWriteRequest.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BufferOffsetSize_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_get_UserBuffer_Protected_get_BufferOffsetSize_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSize_Protected_get_Int32_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSize_Protected_set_Void_Int32_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MobileAuthenticatedStream_Boolean_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
