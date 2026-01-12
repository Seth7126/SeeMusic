using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000434 RID: 1076
[ObfuscatedName("LPKBLPOAADM")]
public class ObjectPublicStHIBoMDUnique : Object
{
	// Token: 0x0600C31E RID: 49950 RVA: 0x00407CBC File Offset: 0x00405EBC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 463850, RefRangeEnd = 463852, XrefRangeStart = 463845, XrefRangeEnd = 463850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicStHIBoMDUnique()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicStHIBoMDUnique>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicStHIBoMDUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600C31F RID: 49951 RVA: 0x00407D08 File Offset: 0x00405F08
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicStHIBoMDUnique()
	{
		Il2CppClassPointerStore<ObjectPublicStHIBoMDUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LPKBLPOAADM");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicStHIBoMDUnique>.NativeClassPtr);
		ObjectPublicStHIBoMDUnique.NativeFieldInfoPtr_field_Public_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicStHIBoMDUnique>.NativeClassPtr, "HIBNDDLLHAG");
		ObjectPublicStHIBoMDUnique.NativeFieldInfoPtr_field_Public_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicStHIBoMDUnique>.NativeClassPtr, "MDDDIIFHGKK");
		ObjectPublicStHIBoMDUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicStHIBoMDUnique>.NativeClassPtr, 100694272);
	}

	// Token: 0x0600C320 RID: 49952 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicStHIBoMDUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17002577 RID: 9591
	// (get) Token: 0x0600C321 RID: 49953 RVA: 0x00407D74 File Offset: 0x00405F74
	// (set) Token: 0x0600C322 RID: 49954 RVA: 0x00407D9D File Offset: 0x00405F9D
	public unsafe string field_Public_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicStHIBoMDUnique.NativeFieldInfoPtr_field_Public_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicStHIBoMDUnique.NativeFieldInfoPtr_field_Public_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17002578 RID: 9592
	// (get) Token: 0x0600C323 RID: 49955 RVA: 0x00407DC4 File Offset: 0x00405FC4
	// (set) Token: 0x0600C324 RID: 49956 RVA: 0x00407DEC File Offset: 0x00405FEC
	public unsafe bool field_Public_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicStHIBoMDUnique.NativeFieldInfoPtr_field_Public_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicStHIBoMDUnique.NativeFieldInfoPtr_field_Public_Boolean_0)) = value;
		}
	}

	// Token: 0x04009E5E RID: 40542
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_String_0;

	// Token: 0x04009E5F RID: 40543
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_Boolean_0;

	// Token: 0x04009E60 RID: 40544
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
