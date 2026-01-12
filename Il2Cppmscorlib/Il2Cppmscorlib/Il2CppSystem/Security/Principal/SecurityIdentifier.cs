using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Principal
{
	// Token: 0x020003EB RID: 1003
	public sealed class SecurityIdentifier : IdentityReference
	{
		// Token: 0x060030EA RID: 12522 RVA: 0x001132F0 File Offset: 0x001114F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1316223, RefRangeEnd = 1316224, XrefRangeStart = 1316210, XrefRangeEnd = 1316223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityIdentifier(string sddlForm)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sddlForm);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x00113354 File Offset: 0x00111554
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1316239, RefRangeEnd = 1316243, XrefRangeStart = 1316224, XrefRangeEnd = 1316239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecurityIdentifier(Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x001133CC File Offset: 0x001115CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316243, XrefRangeEnd = 1316255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateFromBinaryForm(IntPtr binaryForm, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryForm;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_CreateFromBinaryForm_Private_Void_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060030ED RID: 12525 RVA: 0x00113434 File Offset: 0x00111634
		public unsafe int BinaryLength
		{
			[CallerCount(167)]
			[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_get_BinaryLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x00113484 File Offset: 0x00111684
		public unsafe override string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316255, XrefRangeEnd = 1316280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x001134D0 File Offset: 0x001116D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1316280, RefRangeEnd = 1316283, XrefRangeStart = 1316280, XrefRangeEnd = 1316280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong GetSidAuthority()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_GetSidAuthority_Private_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x00113520 File Offset: 0x00111720
		[CallerCount(0)]
		public unsafe byte GetSidSubAuthorityCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_GetSidSubAuthorityCount_Private_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x00113570 File Offset: 0x00111770
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1316283, RefRangeEnd = 1316285, XrefRangeStart = 1316283, XrefRangeEnd = 1316283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint GetSidSubAuthority(byte index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_GetSidSubAuthority_Private_UInt32_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x001135D4 File Offset: 0x001117D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1316296, RefRangeEnd = 1316297, XrefRangeStart = 1316285, XrefRangeEnd = 1316296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SecurityIdentifier sid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x0011363C File Offset: 0x0011183C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316297, XrefRangeEnd = 1316303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x001136A4 File Offset: 0x001118A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316303, XrefRangeEnd = 1316307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(SecurityIdentifier sid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_Equals_Public_Boolean_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x0011370C File Offset: 0x0011190C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1316308, RefRangeEnd = 1316310, XrefRangeStart = 1316307, XrefRangeEnd = 1316308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetBinaryForm(Il2CppStructArray<byte> binaryForm, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_GetBinaryForm_Public_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x00113778 File Offset: 0x00111978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x001137C8 File Offset: 0x001119C8
		[CallerCount(0)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x00113814 File Offset: 0x00111A14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316310, XrefRangeEnd = 1316337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IdentityReference Translate(Type targetType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_Translate_Public_Virtual_IdentityReference_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentityReference>(intPtr3) : null;
			}
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x00113884 File Offset: 0x00111A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(SecurityIdentifier left, SecurityIdentifier right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SecurityIdentifier_SecurityIdentifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x001138F4 File Offset: 0x00111AF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1316161, RefRangeEnd = 1316162, XrefRangeStart = 1316161, XrefRangeEnd = 1316162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(SecurityIdentifier left, SecurityIdentifier right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SecurityIdentifier_SecurityIdentifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x00113964 File Offset: 0x00111B64
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1316386, RefRangeEnd = 1316392, XrefRangeStart = 1316337, XrefRangeEnd = 1316386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ParseSddlForm(string sddlForm)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sddlForm);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_ParseSddlForm_Private_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x001139C4 File Offset: 0x00111BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316392, XrefRangeEnd = 1316400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseAuthority(string s, out ulong result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_TryParseAuthority_Private_Static_Boolean_String_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x00113A30 File Offset: 0x00111C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316400, XrefRangeEnd = 1316408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseSubAuthority(string s, out uint result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityIdentifier.NativeMethodInfoPtr_TryParseSubAuthority_Private_Static_Boolean_String_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x00113A9C File Offset: 0x00111C9C
		// Note: this type is marked as 'beforefieldinit'.
		static SecurityIdentifier()
		{
			Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Principal", "SecurityIdentifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr);
			SecurityIdentifier.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, "buffer");
			SecurityIdentifier.NativeFieldInfoPtr_MaxBinaryLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, "MaxBinaryLength");
			SecurityIdentifier.NativeFieldInfoPtr_MinBinaryLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, "MinBinaryLength");
			SecurityIdentifier.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670196);
			SecurityIdentifier.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670197);
			SecurityIdentifier.NativeMethodInfoPtr_CreateFromBinaryForm_Private_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670198);
			SecurityIdentifier.NativeMethodInfoPtr_get_BinaryLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670199);
			SecurityIdentifier.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670200);
			SecurityIdentifier.NativeMethodInfoPtr_GetSidAuthority_Private_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670201);
			SecurityIdentifier.NativeMethodInfoPtr_GetSidSubAuthorityCount_Private_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670202);
			SecurityIdentifier.NativeMethodInfoPtr_GetSidSubAuthority_Private_UInt32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670203);
			SecurityIdentifier.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670204);
			SecurityIdentifier.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670205);
			SecurityIdentifier.NativeMethodInfoPtr_Equals_Public_Boolean_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670206);
			SecurityIdentifier.NativeMethodInfoPtr_GetBinaryForm_Public_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670207);
			SecurityIdentifier.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670208);
			SecurityIdentifier.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670209);
			SecurityIdentifier.NativeMethodInfoPtr_Translate_Public_Virtual_IdentityReference_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670210);
			SecurityIdentifier.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SecurityIdentifier_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670211);
			SecurityIdentifier.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SecurityIdentifier_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670212);
			SecurityIdentifier.NativeMethodInfoPtr_ParseSddlForm_Private_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670213);
			SecurityIdentifier.NativeMethodInfoPtr_TryParseAuthority_Private_Static_Boolean_String_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670214);
			SecurityIdentifier.NativeMethodInfoPtr_TryParseSubAuthority_Private_Static_Boolean_String_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityIdentifier>.NativeClassPtr, 100670215);
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x00113294 File Offset: 0x00111494
		public SecurityIdentifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x00113C98 File Offset: 0x00111E98
		// (set) Token: 0x06003101 RID: 12545 RVA: 0x00113CCC File Offset: 0x00111ECC
		public unsafe Il2CppStructArray<byte> buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityIdentifier.NativeFieldInfoPtr_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecurityIdentifier.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x00113CF4 File Offset: 0x00111EF4
		// (set) Token: 0x06003103 RID: 12547 RVA: 0x00113D12 File Offset: 0x00111F12
		public unsafe static int MaxBinaryLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SecurityIdentifier.NativeFieldInfoPtr_MaxBinaryLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SecurityIdentifier.NativeFieldInfoPtr_MaxBinaryLength, (void*)(&value));
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x00113D24 File Offset: 0x00111F24
		// (set) Token: 0x06003105 RID: 12549 RVA: 0x00113D42 File Offset: 0x00111F42
		public unsafe static int MinBinaryLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SecurityIdentifier.NativeFieldInfoPtr_MinBinaryLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SecurityIdentifier.NativeFieldInfoPtr_MinBinaryLength, (void*)(&value));
			}
		}

		// Token: 0x04002A92 RID: 10898
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x04002A93 RID: 10899
		private static readonly IntPtr NativeFieldInfoPtr_MaxBinaryLength;

		// Token: 0x04002A94 RID: 10900
		private static readonly IntPtr NativeFieldInfoPtr_MinBinaryLength;

		// Token: 0x04002A95 RID: 10901
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002A96 RID: 10902
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002A97 RID: 10903
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromBinaryForm_Private_Void_IntPtr_Int32_0;

		// Token: 0x04002A98 RID: 10904
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryLength_Public_get_Int32_0;

		// Token: 0x04002A99 RID: 10905
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0;

		// Token: 0x04002A9A RID: 10906
		private static readonly IntPtr NativeMethodInfoPtr_GetSidAuthority_Private_UInt64_0;

		// Token: 0x04002A9B RID: 10907
		private static readonly IntPtr NativeMethodInfoPtr_GetSidSubAuthorityCount_Private_Byte_0;

		// Token: 0x04002A9C RID: 10908
		private static readonly IntPtr NativeMethodInfoPtr_GetSidSubAuthority_Private_UInt32_Byte_0;

		// Token: 0x04002A9D RID: 10909
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_SecurityIdentifier_0;

		// Token: 0x04002A9E RID: 10910
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002A9F RID: 10911
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_SecurityIdentifier_0;

		// Token: 0x04002AA0 RID: 10912
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryForm_Public_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002AA1 RID: 10913
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002AA2 RID: 10914
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04002AA3 RID: 10915
		private static readonly IntPtr NativeMethodInfoPtr_Translate_Public_Virtual_IdentityReference_Type_0;

		// Token: 0x04002AA4 RID: 10916
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SecurityIdentifier_SecurityIdentifier_0;

		// Token: 0x04002AA5 RID: 10917
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SecurityIdentifier_SecurityIdentifier_0;

		// Token: 0x04002AA6 RID: 10918
		private static readonly IntPtr NativeMethodInfoPtr_ParseSddlForm_Private_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04002AA7 RID: 10919
		private static readonly IntPtr NativeMethodInfoPtr_TryParseAuthority_Private_Static_Boolean_String_byref_UInt64_0;

		// Token: 0x04002AA8 RID: 10920
		private static readonly IntPtr NativeMethodInfoPtr_TryParseSubAuthority_Private_Static_Boolean_String_byref_UInt32_0;
	}
}
