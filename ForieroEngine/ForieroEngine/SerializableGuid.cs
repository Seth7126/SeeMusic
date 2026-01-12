using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200003F RID: 63
[Serializable]
public sealed class SerializableGuid : ValueType
{
	// Token: 0x06000289 RID: 649 RVA: 0x0000C068 File Offset: 0x0000A268
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115677, XrefRangeEnd = 1115678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SerializableGuid(Guid guid)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref guid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr__ctor_Public_Void_Guid_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600028A RID: 650 RVA: 0x0000C0CC File Offset: 0x0000A2CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115678, XrefRangeEnd = 1115682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool Equals(Object obj)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0000C138 File Offset: 0x0000A338
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115682, XrefRangeEnd = 1115683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override int GetHashCode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x0000C190 File Offset: 0x0000A390
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115683, XrefRangeEnd = 1115692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnAfterDeserialize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115692, XrefRangeEnd = 1115694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnBeforeSerialize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x0000C220 File Offset: 0x0000A420
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115694, XrefRangeEnd = 1115695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600028F RID: 655 RVA: 0x0000C270 File Offset: 0x0000A470
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115695, XrefRangeEnd = 1115696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool operator ==(SerializableGuid a, SerializableGuid b)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SerializableGuid_SerializableGuid_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x0000C2EC File Offset: 0x0000A4EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115696, XrefRangeEnd = 1115697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool operator !=(SerializableGuid a, SerializableGuid b)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SerializableGuid_SerializableGuid_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000291 RID: 657 RVA: 0x0000C368 File Offset: 0x0000A568
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115697, XrefRangeEnd = 1115698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static implicit operator SerializableGuid(Guid guid)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref guid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_op_Implicit_Public_Static_SerializableGuid_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new SerializableGuid(intPtr);
		}
	}

	// Token: 0x06000292 RID: 658 RVA: 0x0000C3B8 File Offset: 0x0000A5B8
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static implicit operator Guid(SerializableGuid serializable)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(serializable));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_op_Implicit_Public_Static_Guid_SerializableGuid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000293 RID: 659 RVA: 0x0000C418 File Offset: 0x0000A618
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115698, XrefRangeEnd = 1115700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe static implicit operator SerializableGuid(string serializedGuid)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(serializedGuid);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_op_Implicit_Public_Static_SerializableGuid_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new SerializableGuid(intPtr);
		}
	}

	// Token: 0x06000294 RID: 660 RVA: 0x0000C46C File Offset: 0x0000A66C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 511166, RefRangeEnd = 511167, XrefRangeStart = 511166, XrefRangeEnd = 511167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static implicit operator string(SerializableGuid serializedGuid)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(serializedGuid));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableGuid.NativeMethodInfoPtr_op_Implicit_Public_Static_String_SerializableGuid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06000295 RID: 661 RVA: 0x0000C4C4 File Offset: 0x0000A6C4
	// Note: this type is marked as 'beforefieldinit'.
	static SerializableGuid()
	{
		Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "SerializableGuid");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr);
		SerializableGuid.NativeFieldInfoPtr_guid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, "guid");
		SerializableGuid.NativeFieldInfoPtr_serializedGuid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, "serializedGuid");
		SerializableGuid.NativeMethodInfoPtr__ctor_Public_Void_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663514);
		SerializableGuid.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663515);
		SerializableGuid.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663516);
		SerializableGuid.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663517);
		SerializableGuid.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663518);
		SerializableGuid.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663519);
		SerializableGuid.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SerializableGuid_SerializableGuid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663520);
		SerializableGuid.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SerializableGuid_SerializableGuid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663521);
		SerializableGuid.NativeMethodInfoPtr_op_Implicit_Public_Static_SerializableGuid_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663522);
		SerializableGuid.NativeMethodInfoPtr_op_Implicit_Public_Static_Guid_SerializableGuid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663523);
		SerializableGuid.NativeMethodInfoPtr_op_Implicit_Public_Static_SerializableGuid_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663524);
		SerializableGuid.NativeMethodInfoPtr_op_Implicit_Public_Static_String_SerializableGuid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr, 100663525);
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0000C60C File Offset: 0x0000A80C
	public SerializableGuid(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x06000297 RID: 663 RVA: 0x0000C615 File Offset: 0x0000A815
	public SerializableGuid()
		: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializableGuid>.NativeClassPtr))
	{
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x06000298 RID: 664 RVA: 0x0000C628 File Offset: 0x0000A828
	// (set) Token: 0x06000299 RID: 665 RVA: 0x0000C650 File Offset: 0x0000A850
	public unsafe Guid guid
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableGuid.NativeFieldInfoPtr_guid);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableGuid.NativeFieldInfoPtr_guid)) = value;
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x0600029A RID: 666 RVA: 0x0000C674 File Offset: 0x0000A874
	// (set) Token: 0x0600029B RID: 667 RVA: 0x0000C69D File Offset: 0x0000A89D
	public unsafe string serializedGuid
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableGuid.NativeFieldInfoPtr_serializedGuid);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableGuid.NativeFieldInfoPtr_serializedGuid), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x040001A3 RID: 419
	private static readonly IntPtr NativeFieldInfoPtr_guid;

	// Token: 0x040001A4 RID: 420
	private static readonly IntPtr NativeFieldInfoPtr_serializedGuid;

	// Token: 0x040001A5 RID: 421
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Guid_0;

	// Token: 0x040001A6 RID: 422
	private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	// Token: 0x040001A7 RID: 423
	private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	// Token: 0x040001A8 RID: 424
	private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

	// Token: 0x040001A9 RID: 425
	private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

	// Token: 0x040001AA RID: 426
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

	// Token: 0x040001AB RID: 427
	private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SerializableGuid_SerializableGuid_0;

	// Token: 0x040001AC RID: 428
	private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SerializableGuid_SerializableGuid_0;

	// Token: 0x040001AD RID: 429
	private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SerializableGuid_Guid_0;

	// Token: 0x040001AE RID: 430
	private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Guid_SerializableGuid_0;

	// Token: 0x040001AF RID: 431
	private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SerializableGuid_String_0;

	// Token: 0x040001B0 RID: 432
	private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_String_SerializableGuid_0;
}
