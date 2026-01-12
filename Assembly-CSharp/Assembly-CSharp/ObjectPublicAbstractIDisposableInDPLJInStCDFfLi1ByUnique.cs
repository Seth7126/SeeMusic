using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Threading;

// Token: 0x020000FE RID: 254
[ObfuscatedName("CJDKACIKAEM")]
public class ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique : Object
{
	// Token: 0x06002E97 RID: 11927 RVA: 0x000F9F88 File Offset: 0x000F8188
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 120542, RefRangeEnd = 120547, XrefRangeStart = 120519, XrefRangeEnd = 120542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique(Il2CppStringArray param_1, FfmpegCommand param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002E98 RID: 11928 RVA: 0x000FA004 File Offset: 0x000F8204
	[CallerCount(0)]
	public unsafe virtual string Method_Protected_Abstract_Virtual_New_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06002E99 RID: 11929 RVA: 0x000FA05C File Offset: 0x000F825C
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 120557, RefRangeEnd = 120561, XrefRangeStart = 120547, XrefRangeEnd = 120557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Protected_Void_BinaryReader_Int32_0(BinaryReader param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_Void_BinaryReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x1700093F RID: 2367
	// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x000FA520 File Offset: 0x000F8720
	// (set) Token: 0x06002E9A RID: 11930 RVA: 0x000FA0C8 File Offset: 0x000F82C8
	public unsafe bool prop_Boolean_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700093E RID: 2366
	// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x000FA4C8 File Offset: 0x000F86C8
	// (set) Token: 0x06002E9B RID: 11931 RVA: 0x000FA11C File Offset: 0x000F831C
	public unsafe List<Thread> prop_List_1_Thread_0
	{
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_get_List_1_Thread_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Thread>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_set_Void_List_1_Thread_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06002E9C RID: 11932 RVA: 0x000FA178 File Offset: 0x000F8378
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 120565, RefRangeEnd = 120567, XrefRangeStart = 120561, XrefRangeEnd = 120565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique Method_Public_Static_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_Il2CppStringArray_FfmpegCommand_0(Il2CppStringArray param_0, FfmpegCommand param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_Il2CppStringArray_FfmpegCommand_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>(intPtr3) : null;
	}

	// Token: 0x1700093D RID: 2365
	// (get) Token: 0x06002E9D RID: 11933 RVA: 0x000FA1F0 File Offset: 0x000F83F0
	// (set) Token: 0x06002EA1 RID: 11937 RVA: 0x000FA364 File Offset: 0x000F8564
	public unsafe Il2CppReferenceArray<List<Il2CppStructArray<byte>>> prop_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0
	{
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_get_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<Il2CppStructArray<byte>>>>(intPtr3) : null;
		}
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_set_Void_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700093C RID: 2364
	// (get) Token: 0x06002E9E RID: 11934 RVA: 0x000FA248 File Offset: 0x000F8448
	// (set) Token: 0x06002E9F RID: 11935 RVA: 0x000FA2A0 File Offset: 0x000F84A0
	public unsafe FfmpegCommand prop_FfmpegCommand_0
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_get_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FfmpegCommand>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Private_set_Void_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06002EA0 RID: 11936 RVA: 0x000FA2FC File Offset: 0x000F84FC
	[CallerCount(51)]
	[CachedScanResults(RefRangeStart = 120578, RefRangeEnd = 120629, XrefRangeStart = 120567, XrefRangeEnd = 120578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<byte> Method_Public_Il2CppStructArray_1_Byte_Int32_0(int param_1 = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}
	}

	// Token: 0x06002EA2 RID: 11938 RVA: 0x000FA3C0 File Offset: 0x000F85C0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 120681, RefRangeEnd = 120683, XrefRangeStart = 120629, XrefRangeEnd = 120681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06002EA3 RID: 11939 RVA: 0x000FA40C File Offset: 0x000F860C
	[CallerCount(0)]
	public unsafe virtual void Method_Protected_Abstract_Virtual_New_Void_String_Int32_0(string param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002EA4 RID: 11940 RVA: 0x000FA484 File Offset: 0x000F8684
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 120705, RefRangeEnd = 120707, XrefRangeStart = 120683, XrefRangeEnd = 120705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Dispose()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002EA7 RID: 11943 RVA: 0x000FA570 File Offset: 0x000F8770
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120707, XrefRangeEnd = 120720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x000FA5B4 File Offset: 0x000F87B4
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CJDKACIKAEM");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Protected_Static_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "DPBMJEFLFAP");
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Protected_Static_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "LJNNPGILOIM");
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "CDJGGKPIBDE");
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_FfmpegCommand_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "<NKGGPBLLHJJ>k__BackingField");
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "<ONINHJLNLAK>k__BackingField");
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "BFNFGJBAPFK");
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_List_1_Thread_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "<JAIJDPJCHFA>k__BackingField");
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "<BOBGBCMDADJ>k__BackingField");
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670622);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670623);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_Void_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670624);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670625);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_set_Void_List_1_Thread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670626);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Public_Static_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_Il2CppStringArray_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670627);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_get_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670628);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_get_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670629);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Private_set_Void_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670630);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670631);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_set_Void_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670632);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670633);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670634);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670635);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_get_List_1_Thread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670636);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670637);
		ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, 100670638);
	}

	// Token: 0x06002EA9 RID: 11945 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000934 RID: 2356
	// (get) Token: 0x06002EAA RID: 11946 RVA: 0x000FA7D8 File Offset: 0x000F89D8
	// (set) Token: 0x06002EAB RID: 11947 RVA: 0x000FA7F6 File Offset: 0x000F89F6
	public unsafe static int field_Protected_Static_Int32_0
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Protected_Static_Int32_0, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Protected_Static_Int32_0, (void*)(&value));
		}
	}

	// Token: 0x17000935 RID: 2357
	// (get) Token: 0x06002EAC RID: 11948 RVA: 0x000FA808 File Offset: 0x000F8A08
	// (set) Token: 0x06002EAD RID: 11949 RVA: 0x000FA826 File Offset: 0x000F8A26
	public unsafe static int field_Protected_Static_Int32_1
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Protected_Static_Int32_1, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Protected_Static_Int32_1, (void*)(&value));
		}
	}

	// Token: 0x17000936 RID: 2358
	// (get) Token: 0x06002EAE RID: 11950 RVA: 0x000FA838 File Offset: 0x000F8A38
	// (set) Token: 0x06002EAF RID: 11951 RVA: 0x000FA86C File Offset: 0x000F8A6C
	public unsafe Il2CppStringArray field_Private_Il2CppStringArray_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000937 RID: 2359
	// (get) Token: 0x06002EB0 RID: 11952 RVA: 0x000FA894 File Offset: 0x000F8A94
	// (set) Token: 0x06002EB1 RID: 11953 RVA: 0x000FA8C8 File Offset: 0x000F8AC8
	public unsafe FfmpegCommand field_Private_FfmpegCommand_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_FfmpegCommand_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<FfmpegCommand>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_FfmpegCommand_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000938 RID: 2360
	// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x000FA8F0 File Offset: 0x000F8AF0
	// (set) Token: 0x06002EB3 RID: 11955 RVA: 0x000FA924 File Offset: 0x000F8B24
	public unsafe Il2CppReferenceArray<List<Il2CppStructArray<byte>>> field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<Il2CppStructArray<byte>>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000939 RID: 2361
	// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x000FA94C File Offset: 0x000F8B4C
	// (set) Token: 0x06002EB5 RID: 11957 RVA: 0x000FA980 File Offset: 0x000F8B80
	public unsafe Il2CppStringArray field_Private_Il2CppStringArray_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700093A RID: 2362
	// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x000FA9A8 File Offset: 0x000F8BA8
	// (set) Token: 0x06002EB7 RID: 11959 RVA: 0x000FA9DC File Offset: 0x000F8BDC
	public unsafe List<Thread> field_Private_List_1_Thread_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_List_1_Thread_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Thread>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_List_1_Thread_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700093B RID: 2363
	// (get) Token: 0x06002EB8 RID: 11960 RVA: 0x000FAA04 File Offset: 0x000F8C04
	// (set) Token: 0x06002EB9 RID: 11961 RVA: 0x000FAA2C File Offset: 0x000F8C2C
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x04002581 RID: 9601
	private static readonly IntPtr NativeFieldInfoPtr_field_Protected_Static_Int32_0;

	// Token: 0x04002582 RID: 9602
	private static readonly IntPtr NativeFieldInfoPtr_field_Protected_Static_Int32_1;

	// Token: 0x04002583 RID: 9603
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_0;

	// Token: 0x04002584 RID: 9604
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_FfmpegCommand_0;

	// Token: 0x04002585 RID: 9605
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0;

	// Token: 0x04002586 RID: 9606
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_1;

	// Token: 0x04002587 RID: 9607
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_Thread_0;

	// Token: 0x04002588 RID: 9608
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x04002589 RID: 9609
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0;

	// Token: 0x0400258A RID: 9610
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_String_0;

	// Token: 0x0400258B RID: 9611
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Void_BinaryReader_Int32_0;

	// Token: 0x0400258C RID: 9612
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_set_Void_Boolean_0;

	// Token: 0x0400258D RID: 9613
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_set_Void_List_1_Thread_0;

	// Token: 0x0400258E RID: 9614
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_Il2CppStringArray_FfmpegCommand_0;

	// Token: 0x0400258F RID: 9615
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_get_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0;

	// Token: 0x04002590 RID: 9616
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_get_FfmpegCommand_0;

	// Token: 0x04002591 RID: 9617
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_FfmpegCommand_0;

	// Token: 0x04002592 RID: 9618
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Byte_Int32_0;

	// Token: 0x04002593 RID: 9619
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_set_Void_Il2CppReferenceArray_1_List_1_Il2CppStructArray_1_Byte_0;

	// Token: 0x04002594 RID: 9620
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_0;

	// Token: 0x04002595 RID: 9621
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_String_Int32_0;

	// Token: 0x04002596 RID: 9622
	private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

	// Token: 0x04002597 RID: 9623
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_get_List_1_Thread_0;

	// Token: 0x04002598 RID: 9624
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_get_Boolean_0;

	// Token: 0x04002599 RID: 9625
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x020000FF RID: 255
	[ObfuscatedName("CJDKACIKAEM/BJONMFKPIGL")]
	public class InterfaceNPublicAbstractInBGGeByDLgeInInUnique : Il2CppObjectBase
	{
		// Token: 0x06002EBA RID: 11962 RVA: 0x000FAA50 File Offset: 0x000F8C50
		[CallerCount(0)]
		public unsafe virtual Il2CppStructArray<byte> GetOutputBytes(int param_1 = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.InterfaceNPublicAbstractInBGGeByDLgeInInUnique.NativeMethodInfoPtr_GetOutputBytes_Public_Abstract_Virtual_New_Il2CppStructArray_1_Byte_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06002EBB RID: 11963 RVA: 0x000FAAC4 File Offset: 0x000F8CC4
		public unsafe virtual int prop_Int32_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.InterfaceNPublicAbstractInBGGeByDLgeInInUnique.NativeMethodInfoPtr_get_OutputOptionsCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000FAB1F File Offset: 0x000F8D1F
		// Note: this type is marked as 'beforefieldinit'.
		static InterfaceNPublicAbstractInBGGeByDLgeInInUnique()
		{
			Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.InterfaceNPublicAbstractInBGGeByDLgeInInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "BJONMFKPIGL");
			ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.InterfaceNPublicAbstractInBGGeByDLgeInInUnique.NativeMethodInfoPtr_GetOutputBytes_Public_Abstract_Virtual_New_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.InterfaceNPublicAbstractInBGGeByDLgeInInUnique>.NativeClassPtr, 100670639);
			ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.InterfaceNPublicAbstractInBGGeByDLgeInInUnique.NativeMethodInfoPtr_get_OutputOptionsCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.InterfaceNPublicAbstractInBGGeByDLgeInInUnique>.NativeClassPtr, 100670640);
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x000FAB5D File Offset: 0x000F8D5D
		public InterfaceNPublicAbstractInBGGeByDLgeInInUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400259A RID: 9626
		private static readonly IntPtr NativeMethodInfoPtr_GetOutputBytes_Public_Abstract_Virtual_New_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x0400259B RID: 9627
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputOptionsCount_Public_Abstract_Virtual_New_get_Int32_0;
	}

	// Token: 0x02000100 RID: 256
	[ObfuscatedName("CJDKACIKAEM/HJENEPJIHGH")]
	public sealed class ObjectNPrivateSealedInstObUnique : Object
	{
		// Token: 0x06002EBE RID: 11966 RVA: 0x000FAB68 File Offset: 0x000F8D68
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedInstObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x000FABB4 File Offset: 0x000F8DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 120517, XrefRangeEnd = 120519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x000FABF8 File Offset: 0x000F8DF8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedInstObUnique()
		{
			Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>.NativeClassPtr, "HJENEPJIHGH");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique>.NativeClassPtr);
			ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeFieldInfoPtr_streamId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique>.NativeClassPtr, "streamId");
			ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeFieldInfoPtr_field_Public_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique>.NativeClassPtr, "<>4__this");
			ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique>.NativeClassPtr, 100670641);
			ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique>.NativeClassPtr, 100670642);
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedInstObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06002EC2 RID: 11970 RVA: 0x000FAC74 File Offset: 0x000F8E74
		// (set) Token: 0x06002EC3 RID: 11971 RVA: 0x000FAC9C File Offset: 0x000F8E9C
		public unsafe int streamId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeFieldInfoPtr_streamId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeFieldInfoPtr_streamId)) = value;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06002EC4 RID: 11972 RVA: 0x000FACC0 File Offset: 0x000F8EC0
		// (set) Token: 0x06002EC5 RID: 11973 RVA: 0x000FACF4 File Offset: 0x000F8EF4
		public unsafe ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique field_Public_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeFieldInfoPtr_field_Public_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique.ObjectNPrivateSealedInstObUnique.NativeFieldInfoPtr_field_Public_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400259C RID: 9628
		private static readonly IntPtr NativeFieldInfoPtr_streamId;

		// Token: 0x0400259D RID: 9629
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique_0;

		// Token: 0x0400259E RID: 9630
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400259F RID: 9631
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}
}
