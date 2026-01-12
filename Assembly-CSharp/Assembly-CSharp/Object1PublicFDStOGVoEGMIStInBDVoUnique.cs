using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO.Pipes;

// Token: 0x02000152 RID: 338
[ObfuscatedName("IMJFFPHFKLC")]
public class Object1PublicFDStOGVoEGMIStInBDVoUnique : ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique
{
	// Token: 0x06004151 RID: 16721 RVA: 0x00160CBC File Offset: 0x0015EEBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158417, XrefRangeEnd = 158422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Protected_Virtual_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicFDStOGVoEGMIStInBDVoUnique.NativeMethodInfoPtr_Method_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06004152 RID: 16722 RVA: 0x00160D14 File Offset: 0x0015EF14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158422, XrefRangeEnd = 158468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicFDStOGVoEGMIStInBDVoUnique.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004153 RID: 16723 RVA: 0x00160D8C File Offset: 0x0015EF8C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 158469, RefRangeEnd = 158470, XrefRangeStart = 158468, XrefRangeEnd = 158469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicFDStOGVoEGMIStInBDVoUnique(Il2CppStringArray param_1, FfmpegCommand param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicFDStOGVoEGMIStInBDVoUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004154 RID: 16724 RVA: 0x00160E08 File Offset: 0x0015F008
	// Note: this type is marked as 'beforefieldinit'.
	static Object1PublicFDStOGVoEGMIStInBDVoUnique()
	{
		Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "IMJFFPHFKLC");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique>.NativeClassPtr);
		Object1PublicFDStOGVoEGMIStInBDVoUnique.NativeMethodInfoPtr_Method_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique>.NativeClassPtr, 100673977);
		Object1PublicFDStOGVoEGMIStInBDVoUnique.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique>.NativeClassPtr, 100673978);
		Object1PublicFDStOGVoEGMIStInBDVoUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique>.NativeClassPtr, 100673979);
	}

	// Token: 0x06004155 RID: 16725 RVA: 0x00160E74 File Offset: 0x0015F074
	public Object1PublicFDStOGVoEGMIStInBDVoUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040035B5 RID: 13749
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_String_0;

	// Token: 0x040035B6 RID: 13750
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0;

	// Token: 0x040035B7 RID: 13751
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0;

	// Token: 0x02000153 RID: 339
	[ObfuscatedName("IMJFFPHFKLC/PPFFBLDDNJB")]
	public sealed class ObjectNPrivateSealedObStpiNastUnique : Object
	{
		// Token: 0x06004156 RID: 16726 RVA: 0x00160E80 File Offset: 0x0015F080
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedObStpiNastUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x00160ECC File Offset: 0x0015F0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 158395, XrefRangeEnd = 158417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x00160F10 File Offset: 0x0015F110
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedObStpiNastUnique()
		{
			Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique>.NativeClassPtr, "PPFFBLDDNJB");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr);
			Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_field_Public_Object1PublicFDStOGVoEGMIStInBDVoUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, "<>4__this");
			Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_pipeFileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, "pipeFileName");
			Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, "stream");
			Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, 100673980);
			Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique>.NativeClassPtr, 100673981);
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedObStpiNastUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x0600415A RID: 16730 RVA: 0x00160FA0 File Offset: 0x0015F1A0
		// (set) Token: 0x0600415B RID: 16731 RVA: 0x00160FD4 File Offset: 0x0015F1D4
		public unsafe Object1PublicFDStOGVoEGMIStInBDVoUnique field_Public_Object1PublicFDStOGVoEGMIStInBDVoUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_field_Public_Object1PublicFDStOGVoEGMIStInBDVoUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object1PublicFDStOGVoEGMIStInBDVoUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_field_Public_Object1PublicFDStOGVoEGMIStInBDVoUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x0600415C RID: 16732 RVA: 0x00160FFC File Offset: 0x0015F1FC
		// (set) Token: 0x0600415D RID: 16733 RVA: 0x00161025 File Offset: 0x0015F225
		public unsafe string pipeFileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_pipeFileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_pipeFileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x0600415E RID: 16734 RVA: 0x0016104C File Offset: 0x0015F24C
		// (set) Token: 0x0600415F RID: 16735 RVA: 0x00161080 File Offset: 0x0015F280
		public unsafe NamedPipeServerStream stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamedPipeServerStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicFDStOGVoEGMIStInBDVoUnique.ObjectNPrivateSealedObStpiNastUnique.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040035B8 RID: 13752
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Object1PublicFDStOGVoEGMIStInBDVoUnique_0;

		// Token: 0x040035B9 RID: 13753
		private static readonly IntPtr NativeFieldInfoPtr_pipeFileName;

		// Token: 0x040035BA RID: 13754
		private static readonly IntPtr NativeFieldInfoPtr_stream;

		// Token: 0x040035BB RID: 13755
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040035BC RID: 13756
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}
}
