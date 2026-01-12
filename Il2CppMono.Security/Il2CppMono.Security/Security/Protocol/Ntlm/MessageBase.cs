using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.Protocol.Ntlm
{
	// Token: 0x02000031 RID: 49
	public class MessageBase : Object
	{
		// Token: 0x06000284 RID: 644 RVA: 0x0000DE90 File Offset: 0x0000C090
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MessageBase(int messageType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MessageBase>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref messageType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MessageBase.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000DEF0 File Offset: 0x0000C0F0
		// (set) Token: 0x06000286 RID: 646 RVA: 0x0000DF40 File Offset: 0x0000C140
		public unsafe NtlmFlags Flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MessageBase.NativeMethodInfoPtr_get_Flags_Public_get_NtlmFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MessageBase.NativeMethodInfoPtr_set_Flags_Public_set_Void_NtlmFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000DF94 File Offset: 0x0000C194
		public unsafe int Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MessageBase.NativeMethodInfoPtr_get_Type_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000DFE4 File Offset: 0x0000C1E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1106045, RefRangeEnd = 1106048, XrefRangeStart = 1106037, XrefRangeEnd = 1106045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> PrepareMessage(int messageSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref messageSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MessageBase.NativeMethodInfoPtr_PrepareMessage_Protected_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000E04C File Offset: 0x0000C24C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1106056, RefRangeEnd = 1106059, XrefRangeStart = 1106048, XrefRangeEnd = 1106056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Decode(Il2CppStructArray<byte> message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MessageBase.NativeMethodInfoPtr_Decode_Protected_Virtual_New_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000E0B0 File Offset: 0x0000C2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106059, XrefRangeEnd = 1106066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckHeader(Il2CppStructArray<byte> message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MessageBase.NativeMethodInfoPtr_CheckHeader_Protected_Boolean_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000E118 File Offset: 0x0000C318
		[CallerCount(0)]
		public unsafe virtual Il2CppStructArray<byte> GetBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MessageBase.NativeMethodInfoPtr_GetBytes_Public_Abstract_Virtual_New_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000E17C File Offset: 0x0000C37C
		// Note: this type is marked as 'beforefieldinit'.
		static MessageBase()
		{
			Il2CppClassPointerStore<MessageBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Protocol.Ntlm", "MessageBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MessageBase>.NativeClassPtr);
			MessageBase.NativeFieldInfoPtr_header = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, "header");
			MessageBase.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, "_type");
			MessageBase.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, "_flags");
			MessageBase.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, 100663583);
			MessageBase.NativeMethodInfoPtr_get_Flags_Public_get_NtlmFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, 100663584);
			MessageBase.NativeMethodInfoPtr_set_Flags_Public_set_Void_NtlmFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, 100663585);
			MessageBase.NativeMethodInfoPtr_get_Type_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, 100663586);
			MessageBase.NativeMethodInfoPtr_PrepareMessage_Protected_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, 100663587);
			MessageBase.NativeMethodInfoPtr_Decode_Protected_Virtual_New_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, 100663588);
			MessageBase.NativeMethodInfoPtr_CheckHeader_Protected_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, 100663589);
			MessageBase.NativeMethodInfoPtr_GetBytes_Public_Abstract_Virtual_New_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageBase>.NativeClassPtr, 100663590);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002190 File Offset: 0x00000390
		public MessageBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000E288 File Offset: 0x0000C488
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0000E2B3 File Offset: 0x0000C4B3
		public unsafe static Il2CppStructArray<byte> header
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MessageBase.NativeFieldInfoPtr_header, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MessageBase.NativeFieldInfoPtr_header, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000E2C8 File Offset: 0x0000C4C8
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000E2F0 File Offset: 0x0000C4F0
		public unsafe int _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MessageBase.NativeFieldInfoPtr__type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MessageBase.NativeFieldInfoPtr__type)) = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000E314 File Offset: 0x0000C514
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000E33C File Offset: 0x0000C53C
		public unsafe NtlmFlags _flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MessageBase.NativeFieldInfoPtr__flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MessageBase.NativeFieldInfoPtr__flags)) = value;
			}
		}

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeFieldInfoPtr_header;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeFieldInfoPtr__flags;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Int32_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Public_get_NtlmFlags_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_set_Flags_Public_set_Void_NtlmFlags_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_Int32_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_PrepareMessage_Protected_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Protected_Virtual_New_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_CheckHeader_Protected_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Abstract_Virtual_New_Il2CppStructArray_1_Byte_0;
	}
}
