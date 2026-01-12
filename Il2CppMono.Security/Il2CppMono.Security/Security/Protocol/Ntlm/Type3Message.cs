using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono.Security.Protocol.Ntlm
{
	// Token: 0x02000037 RID: 55
	public class Type3Message : MessageBase
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x0000EBD8 File Offset: 0x0000CDD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1106193, RefRangeEnd = 1106194, XrefRangeStart = 1106156, XrefRangeEnd = 1106193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type3Message(Type2Message type2)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Type3Message>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type3Message.NativeMethodInfoPtr__ctor_Public_Void_Type2Message_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000EC3C File Offset: 0x0000CE3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106194, XrefRangeEnd = 1106200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Type3Message.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000F4 RID: 244
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000EC8C File Offset: 0x0000CE8C
		public unsafe string Domain
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1106205, RefRangeEnd = 1106206, XrefRangeStart = 1106200, XrefRangeEnd = 1106205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type3Message.NativeMethodInfoPtr_set_Domain_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		public unsafe string Password
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type3Message.NativeMethodInfoPtr_set_Password_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000ED44 File Offset: 0x0000CF44
		public unsafe string Username
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type3Message.NativeMethodInfoPtr_set_Username_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000EDA0 File Offset: 0x0000CFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106206, XrefRangeEnd = 1106242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Decode(Il2CppStructArray<byte> message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Type3Message.NativeMethodInfoPtr_Decode_Protected_Virtual_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000EE04 File Offset: 0x0000D004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106242, XrefRangeEnd = 1106246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string DecodeString(Il2CppStructArray<byte> buffer, int offset, int len)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type3Message.NativeMethodInfoPtr_DecodeString_Private_String_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000EE8C File Offset: 0x0000D08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106246, XrefRangeEnd = 1106253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> EncodeString(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type3Message.NativeMethodInfoPtr_EncodeString_Private_Il2CppStructArray_1_Byte_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000EEFC File Offset: 0x0000D0FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106253, XrefRangeEnd = 1106300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> GetBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Type3Message.NativeMethodInfoPtr_GetBytes_Public_Virtual_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000EF60 File Offset: 0x0000D160
		// Note: this type is marked as 'beforefieldinit'.
		static Type3Message()
		{
			Il2CppClassPointerStore<Type3Message>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Protocol.Ntlm", "Type3Message");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Type3Message>.NativeClassPtr);
			Type3Message.NativeFieldInfoPtr__level = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_level");
			Type3Message.NativeFieldInfoPtr__challenge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_challenge");
			Type3Message.NativeFieldInfoPtr__host = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_host");
			Type3Message.NativeFieldInfoPtr__domain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_domain");
			Type3Message.NativeFieldInfoPtr__username = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_username");
			Type3Message.NativeFieldInfoPtr__password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_password");
			Type3Message.NativeFieldInfoPtr__type2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_type2");
			Type3Message.NativeFieldInfoPtr__lm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_lm");
			Type3Message.NativeFieldInfoPtr__nt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, "_nt");
			Type3Message.NativeMethodInfoPtr__ctor_Public_Void_Type2Message_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663606);
			Type3Message.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663607);
			Type3Message.NativeMethodInfoPtr_set_Domain_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663608);
			Type3Message.NativeMethodInfoPtr_set_Password_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663609);
			Type3Message.NativeMethodInfoPtr_set_Username_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663610);
			Type3Message.NativeMethodInfoPtr_Decode_Protected_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663611);
			Type3Message.NativeMethodInfoPtr_DecodeString_Private_String_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663612);
			Type3Message.NativeMethodInfoPtr_EncodeString_Private_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663613);
			Type3Message.NativeMethodInfoPtr_GetBytes_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type3Message>.NativeClassPtr, 100663614);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
		public Type3Message(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000F0F8 File Offset: 0x0000D2F8
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000F120 File Offset: 0x0000D320
		public unsafe NtlmAuthLevel _level
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__level);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__level)) = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000F144 File Offset: 0x0000D344
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000F178 File Offset: 0x0000D378
		public unsafe Il2CppStructArray<byte> _challenge
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__challenge);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__challenge), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000F1A0 File Offset: 0x0000D3A0
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000F1C9 File Offset: 0x0000D3C9
		public unsafe string _host
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__host);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__host), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000F219 File Offset: 0x0000D419
		public unsafe string _domain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__domain);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__domain), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000F240 File Offset: 0x0000D440
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000F269 File Offset: 0x0000D469
		public unsafe string _username
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__username);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__username), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000F290 File Offset: 0x0000D490
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000F2B9 File Offset: 0x0000D4B9
		public unsafe string _password
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__password);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__password), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000F2E0 File Offset: 0x0000D4E0
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000F314 File Offset: 0x0000D514
		public unsafe Type2Message _type2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__type2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type2Message>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__type2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000F33C File Offset: 0x0000D53C
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000F370 File Offset: 0x0000D570
		public unsafe Il2CppStructArray<byte> _lm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__lm);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__lm), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000F398 File Offset: 0x0000D598
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0000F3CC File Offset: 0x0000D5CC
		public unsafe Il2CppStructArray<byte> _nt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__nt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type3Message.NativeFieldInfoPtr__nt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeFieldInfoPtr__level;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeFieldInfoPtr__challenge;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeFieldInfoPtr__host;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeFieldInfoPtr__domain;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeFieldInfoPtr__username;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeFieldInfoPtr__password;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeFieldInfoPtr__type2;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeFieldInfoPtr__lm;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeFieldInfoPtr__nt;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type2Message_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_set_Domain_Public_set_Void_String_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_set_Password_Public_set_Void_String_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_set_Username_Public_set_Void_String_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Protected_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_DecodeString_Private_String_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_EncodeString_Private_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_Il2CppStructArray_1_Byte_0;
	}
}
