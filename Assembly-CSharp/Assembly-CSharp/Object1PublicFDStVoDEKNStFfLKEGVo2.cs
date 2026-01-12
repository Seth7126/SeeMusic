using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO.Pipes;

// Token: 0x020002E2 RID: 738
[ObfuscatedName("FJIPKNIBJOA")]
public class Object1PublicFDStVoDEKNStFfLKEGVo2 : ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique
{
	// Token: 0x0600846B RID: 33899 RVA: 0x002C0FB4 File Offset: 0x002BF1B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 307788, XrefRangeEnd = 307793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Protected_Virtual_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicFDStVoDEKNStFfLKEGVo2.NativeMethodInfoPtr_Method_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600846C RID: 33900 RVA: 0x002C100C File Offset: 0x002BF20C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29116, RefRangeEnd = 29117, XrefRangeStart = 29116, XrefRangeEnd = 29117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicFDStVoDEKNStFfLKEGVo2(Il2CppStringArray param_1, FfmpegCommand param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicFDStVoDEKNStFfLKEGVo2.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600846D RID: 33901 RVA: 0x002C1088 File Offset: 0x002BF288
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 307793, XrefRangeEnd = 307844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Method_Protected_Virtual_Void_String_Int32_0(string param_1, int param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicFDStVoDEKNStFfLKEGVo2.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600846E RID: 33902 RVA: 0x002C1100 File Offset: 0x002BF300
	// Note: this type is marked as 'beforefieldinit'.
	static Object1PublicFDStVoDEKNStFfLKEGVo2()
	{
		Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FJIPKNIBJOA");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2>.NativeClassPtr);
		Object1PublicFDStVoDEKNStFfLKEGVo2.NativeMethodInfoPtr_Method_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2>.NativeClassPtr, 100684342);
		Object1PublicFDStVoDEKNStFfLKEGVo2.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2>.NativeClassPtr, 100684343);
		Object1PublicFDStVoDEKNStFfLKEGVo2.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2>.NativeClassPtr, 100684344);
	}

	// Token: 0x0600846F RID: 33903 RVA: 0x0001F384 File Offset: 0x0001D584
	public Object1PublicFDStVoDEKNStFfLKEGVo2(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04006B95 RID: 27541
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_String_0;

	// Token: 0x04006B96 RID: 27542
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0;

	// Token: 0x04006B97 RID: 27543
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0;

	// Token: 0x020002E3 RID: 739
	[ObfuscatedName("FJIPKNIBJOA/PBOGPFCCPKF")]
	public sealed class ObjectNPrivateSealedObStpiNastUnique : Object
	{
		// Token: 0x06008470 RID: 33904 RVA: 0x002C116C File Offset: 0x002BF36C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedObStpiNastUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008471 RID: 33905 RVA: 0x002C11B8 File Offset: 0x002BF3B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 307766, XrefRangeEnd = 307788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008472 RID: 33906 RVA: 0x002C11FC File Offset: 0x002BF3FC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedObStpiNastUnique()
		{
			Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2>.NativeClassPtr, "PBOGPFCCPKF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr);
			Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_field_Public_Object1PublicFDStVoDEKNStFfLKEGVo2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, "<>4__this");
			Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_pipeFileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, "pipeFileName");
			Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, "stream");
			Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, 100684345);
			Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, 100684346);
		}

		// Token: 0x06008473 RID: 33907 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedObStpiNastUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170019BF RID: 6591
		// (get) Token: 0x06008474 RID: 33908 RVA: 0x002C128C File Offset: 0x002BF48C
		// (set) Token: 0x06008475 RID: 33909 RVA: 0x002C12C0 File Offset: 0x002BF4C0
		public unsafe Object1PublicFDStVoDEKNStFfLKEGVo2 field_Public_Object1PublicFDStVoDEKNStFfLKEGVo2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_field_Public_Object1PublicFDStVoDEKNStFfLKEGVo2_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object1PublicFDStVoDEKNStFfLKEGVo2>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_field_Public_Object1PublicFDStVoDEKNStFfLKEGVo2_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170019C0 RID: 6592
		// (get) Token: 0x06008476 RID: 33910 RVA: 0x002C12E8 File Offset: 0x002BF4E8
		// (set) Token: 0x06008477 RID: 33911 RVA: 0x002C1311 File Offset: 0x002BF511
		public unsafe string pipeFileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_pipeFileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_pipeFileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170019C1 RID: 6593
		// (get) Token: 0x06008478 RID: 33912 RVA: 0x002C1338 File Offset: 0x002BF538
		// (set) Token: 0x06008479 RID: 33913 RVA: 0x002C136C File Offset: 0x002BF56C
		public unsafe NamedPipeServerStream stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamedPipeServerStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStVoDEKNStFfLKEGVo2.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04006B98 RID: 27544
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Object1PublicFDStVoDEKNStFfLKEGVo2_0;

		// Token: 0x04006B99 RID: 27545
		private static readonly IntPtr NativeFieldInfoPtr_pipeFileName;

		// Token: 0x04006B9A RID: 27546
		private static readonly IntPtr NativeFieldInfoPtr_stream;

		// Token: 0x04006B9B RID: 27547
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04006B9C RID: 27548
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}
}
