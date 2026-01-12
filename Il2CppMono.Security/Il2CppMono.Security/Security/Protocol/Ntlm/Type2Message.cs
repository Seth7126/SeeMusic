using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono.Security.Protocol.Ntlm
{
	// Token: 0x02000036 RID: 54
	public class Type2Message : MessageBase
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x0000E760 File Offset: 0x0000C960
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1106121, RefRangeEnd = 1106122, XrefRangeStart = 1106113, XrefRangeEnd = 1106121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type2Message(Il2CppStructArray<byte> message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Type2Message>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type2Message.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000E7C4 File Offset: 0x0000C9C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106122, XrefRangeEnd = 1106126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Type2Message.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000E814 File Offset: 0x0000CA14
		public unsafe Il2CppStructArray<byte> Nonce
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1106129, RefRangeEnd = 1106132, XrefRangeStart = 1106126, XrefRangeEnd = 1106129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type2Message.NativeMethodInfoPtr_get_Nonce_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000E86C File Offset: 0x0000CA6C
		public unsafe string TargetName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type2Message.NativeMethodInfoPtr_get_TargetName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000E8B8 File Offset: 0x0000CAB8
		public unsafe Il2CppStructArray<byte> TargetInfo
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1106135, RefRangeEnd = 1106138, XrefRangeStart = 1106132, XrefRangeEnd = 1106135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Type2Message.NativeMethodInfoPtr_get_TargetInfo_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000E910 File Offset: 0x0000CB10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106138, XrefRangeEnd = 1106154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Decode(Il2CppStructArray<byte> message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Type2Message.NativeMethodInfoPtr_Decode_Protected_Virtual_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000E974 File Offset: 0x0000CB74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106154, XrefRangeEnd = 1106156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> GetBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Type2Message.NativeMethodInfoPtr_GetBytes_Public_Virtual_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000E9D8 File Offset: 0x0000CBD8
		// Note: this type is marked as 'beforefieldinit'.
		static Type2Message()
		{
			Il2CppClassPointerStore<Type2Message>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Protocol.Ntlm", "Type2Message");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Type2Message>.NativeClassPtr);
			Type2Message.NativeFieldInfoPtr__nonce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, "_nonce");
			Type2Message.NativeFieldInfoPtr__targetName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, "_targetName");
			Type2Message.NativeFieldInfoPtr__targetInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, "_targetInfo");
			Type2Message.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, 100663599);
			Type2Message.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, 100663600);
			Type2Message.NativeMethodInfoPtr_get_Nonce_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, 100663601);
			Type2Message.NativeMethodInfoPtr_get_TargetName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, 100663602);
			Type2Message.NativeMethodInfoPtr_get_TargetInfo_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, 100663603);
			Type2Message.NativeMethodInfoPtr_Decode_Protected_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, 100663604);
			Type2Message.NativeMethodInfoPtr_GetBytes_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Type2Message>.NativeClassPtr, 100663605);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
		public Type2Message(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0000EB04 File Offset: 0x0000CD04
		public unsafe Il2CppStructArray<byte> _nonce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type2Message.NativeFieldInfoPtr__nonce);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type2Message.NativeFieldInfoPtr__nonce), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000EB2C File Offset: 0x0000CD2C
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000EB55 File Offset: 0x0000CD55
		public unsafe string _targetName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type2Message.NativeFieldInfoPtr__targetName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type2Message.NativeFieldInfoPtr__targetName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000EB7C File Offset: 0x0000CD7C
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0000EBB0 File Offset: 0x0000CDB0
		public unsafe Il2CppStructArray<byte> _targetInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type2Message.NativeFieldInfoPtr__targetInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Type2Message.NativeFieldInfoPtr__targetInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeFieldInfoPtr__nonce;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeFieldInfoPtr__targetName;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeFieldInfoPtr__targetInfo;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_get_Nonce_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetName_Public_get_String_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetInfo_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Protected_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Virtual_Il2CppStructArray_1_Byte_0;
	}
}
