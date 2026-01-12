using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

// Token: 0x0200005C RID: 92
[ObfuscatedName("NECMMGFFJJE")]
public class ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique : Object
{
	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06001091 RID: 4241 RVA: 0x00061324 File Offset: 0x0005F524
	// (set) Token: 0x0600109B RID: 4251 RVA: 0x000616CC File Offset: 0x0005F8CC
	public unsafe bool prop_Boolean_0
	{
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_set_Void_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00061374 File Offset: 0x0005F574
	[CallerCount(0)]
	public unsafe virtual IEnumerator Method_Public_Abstract_Virtual_New_IEnumerator_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_IEnumerator_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06001093 RID: 4243 RVA: 0x000613EC File Offset: 0x0005F5EC
	public unsafe FfmpegCommand prop_FfmpegCommand_0
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Protected_get_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCommand>(intPtr3) : null;
		}
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x00061444 File Offset: 0x0005F644
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 52561, RefRangeEnd = 52573, XrefRangeStart = 52559, XrefRangeEnd = 52561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique(FfmpegCommand param_1)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr__ctor_Public_Void_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x000614A8 File Offset: 0x0005F6A8
	[CallerCount(0)]
	public unsafe virtual string Method_Public_Abstract_Virtual_New_String_List_1_String_0(List<string> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_String_List_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06001097 RID: 4247 RVA: 0x0006156C File Offset: 0x0005F76C
	// (set) Token: 0x06001096 RID: 4246 RVA: 0x00061518 File Offset: 0x0005F718
	public unsafe bool prop_Boolean_1
	{
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_get_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x000615BC File Offset: 0x0005F7BC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 52611, RefRangeEnd = 52615, XrefRangeStart = 52581, XrefRangeEnd = 52611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Protected_String_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Protected_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06001099 RID: 4249 RVA: 0x00061620 File Offset: 0x0005F820
	public unsafe virtual bool prop_Boolean_2
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x0006167C File Offset: 0x0005F87C
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Abstract_Virtual_New_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x00061720 File Offset: 0x0005F920
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NECMMGFFJJE");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, "<GDPEANAABIO>k__BackingField");
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, "<LFFMNBCNKEH>k__BackingField");
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_FfmpegCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, "<NKGGPBLLHJJ>k__BackingField");
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666288);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_IEnumerator_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666289);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Protected_get_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666290);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr__ctor_Public_Void_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666291);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_String_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666292);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666293);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_get_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666294);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Protected_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666295);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666296);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666297);
		ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeMethodInfoPtr_Method_Public_set_Void_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique>.NativeClassPtr, 100666298);
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x0600109E RID: 4254 RVA: 0x00061868 File Offset: 0x0005FA68
	// (set) Token: 0x0600109F RID: 4255 RVA: 0x00061890 File Offset: 0x0005FA90
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x060010A0 RID: 4256 RVA: 0x000618B4 File Offset: 0x0005FAB4
	// (set) Token: 0x060010A1 RID: 4257 RVA: 0x000618DC File Offset: 0x0005FADC
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x060010A2 RID: 4258 RVA: 0x00061900 File Offset: 0x0005FB00
	// (set) Token: 0x060010A3 RID: 4259 RVA: 0x00061934 File Offset: 0x0005FB34
	public unsafe FfmpegCommand field_Private_FfmpegCommand_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_FfmpegCommand_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegCommand>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractBoFfBoDCKICKBoFfAMBoUnique.NativeFieldInfoPtr_field_Private_FfmpegCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000DEE RID: 3566
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x04000DEF RID: 3567
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x04000DF0 RID: 3568
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_FfmpegCommand_0;

	// Token: 0x04000DF1 RID: 3569
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_Boolean_0;

	// Token: 0x04000DF2 RID: 3570
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_IEnumerator_String_0;

	// Token: 0x04000DF3 RID: 3571
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_get_FfmpegCommand_0;

	// Token: 0x04000DF4 RID: 3572
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FfmpegCommand_0;

	// Token: 0x04000DF5 RID: 3573
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_String_List_1_String_0;

	// Token: 0x04000DF6 RID: 3574
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_set_Void_Boolean_0;

	// Token: 0x04000DF7 RID: 3575
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_Boolean_1;

	// Token: 0x04000DF8 RID: 3576
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_String_String_0;

	// Token: 0x04000DF9 RID: 3577
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_get_Boolean_0;

	// Token: 0x04000DFA RID: 3578
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_0;

	// Token: 0x04000DFB RID: 3579
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_set_Void_Boolean_1;
}
