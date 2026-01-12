using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;

// Token: 0x02000308 RID: 776
[ObfuscatedName("OELBKKOADFG")]
public class Object1PublicAbstractStTePJFGStAGStUnique : ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique
{
	// Token: 0x17001C02 RID: 7170
	// (get) Token: 0x06008D05 RID: 36101 RVA: 0x002E7B5C File Offset: 0x002E5D5C
	// (set) Token: 0x06008D0C RID: 36108 RVA: 0x002E7E34 File Offset: 0x002E6034
	public unsafe string prop_String_0
	{
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Protected_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06008D06 RID: 36102 RVA: 0x002E7BA8 File Offset: 0x002E5DA8
	[CallerCount(18)]
	[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Public_Virtual_String_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06008D07 RID: 36103 RVA: 0x002E7C18 File Offset: 0x002E5E18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325512, XrefRangeEnd = 325514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Method_Public_Virtual_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008D08 RID: 36104 RVA: 0x002E7C68 File Offset: 0x002E5E68
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override TextReader Method_Public_Virtual_TextReader_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_TextReader_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr3) : null;
		}
	}

	// Token: 0x06008D09 RID: 36105 RVA: 0x002E7CE0 File Offset: 0x002E5EE0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325514, XrefRangeEnd = 325520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override IEnumerator Method_Public_Virtual_IEnumerator_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_IEnumerator_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06008D0A RID: 36106 RVA: 0x002E7D58 File Offset: 0x002E5F58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325520, XrefRangeEnd = 325526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override IEnumerator Method_Public_Virtual_IEnumerator_String_1(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_IEnumerator_String_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06008D0B RID: 36107 RVA: 0x002E7DD0 File Offset: 0x002E5FD0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 325576, RefRangeEnd = 325577, XrefRangeStart = 325526, XrefRangeEnd = 325576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicAbstractStTePJFGStAGStUnique(FfmpegPlayerCommand param_1)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr__ctor_Public_Void_FfmpegPlayerCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008D0D RID: 36109 RVA: 0x002E7E90 File Offset: 0x002E6090
	// Note: this type is marked as 'beforefieldinit'.
	static Object1PublicAbstractStTePJFGStAGStUnique()
	{
		Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "OELBKKOADFG");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr);
		Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, "<DIBEMPKFJHN>k__BackingField");
		Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_TextReader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, "PJAPKNPPNJA");
		Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, "FGJEBHDJPOK");
		Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Protected_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, 100685348);
		Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, 100685349);
		Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, 100685350);
		Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_TextReader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, 100685351);
		Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_IEnumerator_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, 100685352);
		Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Public_Virtual_IEnumerator_String_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, 100685353);
		Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr__ctor_Public_Void_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, 100685354);
		Object1PublicAbstractStTePJFGStAGStUnique.NativeMethodInfoPtr_Method_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, 100685355);
	}

	// Token: 0x06008D0E RID: 36110 RVA: 0x00149A14 File Offset: 0x00147C14
	public Object1PublicAbstractStTePJFGStAGStUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17001BFF RID: 7167
	// (get) Token: 0x06008D0F RID: 36111 RVA: 0x002E7F9C File Offset: 0x002E619C
	// (set) Token: 0x06008D10 RID: 36112 RVA: 0x002E7FC5 File Offset: 0x002E61C5
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17001C00 RID: 7168
	// (get) Token: 0x06008D11 RID: 36113 RVA: 0x002E7FEC File Offset: 0x002E61EC
	// (set) Token: 0x06008D12 RID: 36114 RVA: 0x002E8020 File Offset: 0x002E6220
	public unsafe TextReader field_Private_TextReader_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_TextReader_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_TextReader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001C01 RID: 7169
	// (get) Token: 0x06008D13 RID: 36115 RVA: 0x002E8048 File Offset: 0x002E6248
	// (set) Token: 0x06008D14 RID: 36116 RVA: 0x002E8071 File Offset: 0x002E6271
	public unsafe string field_Private_String_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_String_1);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x040071C8 RID: 29128
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x040071C9 RID: 29129
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextReader_0;

	// Token: 0x040071CA RID: 29130
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

	// Token: 0x040071CB RID: 29131
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_get_String_0;

	// Token: 0x040071CC RID: 29132
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_String_String_0;

	// Token: 0x040071CD RID: 29133
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Void_0;

	// Token: 0x040071CE RID: 29134
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_TextReader_String_0;

	// Token: 0x040071CF RID: 29135
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_IEnumerator_String_0;

	// Token: 0x040071D0 RID: 29136
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_IEnumerator_String_1;

	// Token: 0x040071D1 RID: 29137
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FfmpegPlayerCommand_0;

	// Token: 0x040071D2 RID: 29138
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_String_0;

	// Token: 0x02000309 RID: 777
	[ObfuscatedName("OELBKKOADFG/BBLOCMPAAEJ")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique : Object
	{
		// Token: 0x06008D15 RID: 36117 RVA: 0x002E8098 File Offset: 0x002E6298
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008D16 RID: 36118 RVA: 0x002E80F8 File Offset: 0x002E62F8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008D17 RID: 36119 RVA: 0x002E813C File Offset: 0x002E633C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325467, XrefRangeEnd = 325483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x06008D18 RID: 36120 RVA: 0x002E818C File Offset: 0x002E638C
		public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06008D19 RID: 36121 RVA: 0x002E81E4 File Offset: 0x002E63E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325483, XrefRangeEnd = 325489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001C08 RID: 7176
		// (get) Token: 0x06008D1A RID: 36122 RVA: 0x002E8228 File Offset: 0x002E6428
		public unsafe Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06008D1B RID: 36123 RVA: 0x002E8280 File Offset: 0x002E6480
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique()
		{
			Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, "BBLOCMPAAEJ");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, "<>1__state");
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, "<>2__current");
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_inputPathAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, "inputPathAll");
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, "<>4__this");
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, 100685356);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, 100685357);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, 100685358);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, 100685359);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, 100685360);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique>.NativeClassPtr, 100685361);
		}

		// Token: 0x06008D1C RID: 36124 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001C03 RID: 7171
		// (get) Token: 0x06008D1D RID: 36125 RVA: 0x002E8374 File Offset: 0x002E6574
		// (set) Token: 0x06008D1E RID: 36126 RVA: 0x002E839C File Offset: 0x002E659C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001C04 RID: 7172
		// (get) Token: 0x06008D1F RID: 36127 RVA: 0x002E83C0 File Offset: 0x002E65C0
		// (set) Token: 0x06008D20 RID: 36128 RVA: 0x002E83F4 File Offset: 0x002E65F4
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x06008D21 RID: 36129 RVA: 0x002E841C File Offset: 0x002E661C
		// (set) Token: 0x06008D22 RID: 36130 RVA: 0x002E8445 File Offset: 0x002E6645
		public unsafe string inputPathAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_inputPathAll);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_inputPathAll), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001C06 RID: 7174
		// (get) Token: 0x06008D23 RID: 36131 RVA: 0x002E846C File Offset: 0x002E666C
		// (set) Token: 0x06008D24 RID: 36132 RVA: 0x002E84A0 File Offset: 0x002E66A0
		public unsafe Object1PublicAbstractStTePJFGStAGStUnique field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object1PublicAbstractStTePJFGStAGStUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStinObObObUnique.NativeFieldInfoPtr_field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040071D3 RID: 29139
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040071D4 RID: 29140
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x040071D5 RID: 29141
		private static readonly IntPtr NativeFieldInfoPtr_inputPathAll;

		// Token: 0x040071D6 RID: 29142
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0;

		// Token: 0x040071D7 RID: 29143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040071D8 RID: 29144
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x040071D9 RID: 29145
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x040071DA RID: 29146
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040071DB RID: 29147
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x040071DC RID: 29148
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200030A RID: 778
	[ObfuscatedName("OELBKKOADFG/NMCCGMBAHDO")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique : Object
	{
		// Token: 0x06008D25 RID: 36133 RVA: 0x002E84C8 File Offset: 0x002E66C8
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008D26 RID: 36134 RVA: 0x002E8528 File Offset: 0x002E6728
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008D27 RID: 36135 RVA: 0x002E856C File Offset: 0x002E676C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325489, XrefRangeEnd = 325506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001C0D RID: 7181
		// (get) Token: 0x06008D28 RID: 36136 RVA: 0x002E85BC File Offset: 0x002E67BC
		public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06008D29 RID: 36137 RVA: 0x002E8614 File Offset: 0x002E6814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325506, XrefRangeEnd = 325512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001C0E RID: 7182
		// (get) Token: 0x06008D2A RID: 36138 RVA: 0x002E8658 File Offset: 0x002E6858
		public unsafe Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06008D2B RID: 36139 RVA: 0x002E86B0 File Offset: 0x002E68B0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique()
		{
			Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique>.NativeClassPtr, "NMCCGMBAHDO");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, "<>1__state");
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, "<>2__current");
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, "<>4__this");
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, "path");
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, 100685362);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, 100685363);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, 100685364);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, 100685365);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, 100685366);
			Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique>.NativeClassPtr, 100685367);
		}

		// Token: 0x06008D2C RID: 36140 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001C09 RID: 7177
		// (get) Token: 0x06008D2D RID: 36141 RVA: 0x002E87A4 File Offset: 0x002E69A4
		// (set) Token: 0x06008D2E RID: 36142 RVA: 0x002E87CC File Offset: 0x002E69CC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001C0A RID: 7178
		// (get) Token: 0x06008D2F RID: 36143 RVA: 0x002E87F0 File Offset: 0x002E69F0
		// (set) Token: 0x06008D30 RID: 36144 RVA: 0x002E8824 File Offset: 0x002E6A24
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001C0B RID: 7179
		// (get) Token: 0x06008D31 RID: 36145 RVA: 0x002E884C File Offset: 0x002E6A4C
		// (set) Token: 0x06008D32 RID: 36146 RVA: 0x002E8880 File Offset: 0x002E6A80
		public unsafe Object1PublicAbstractStTePJFGStAGStUnique field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object1PublicAbstractStTePJFGStAGStUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001C0C RID: 7180
		// (get) Token: 0x06008D33 RID: 36147 RVA: 0x002E88A8 File Offset: 0x002E6AA8
		// (set) Token: 0x06008D34 RID: 36148 RVA: 0x002E88D1 File Offset: 0x002E6AD1
		public unsafe string path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicAbstractStTePJFGStAGStUnique.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObStObpaObObUnique.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040071DD RID: 29149
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040071DE RID: 29150
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x040071DF RID: 29151
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Object1PublicAbstractStTePJFGStAGStUnique_0;

		// Token: 0x040071E0 RID: 29152
		private static readonly IntPtr NativeFieldInfoPtr_path;

		// Token: 0x040071E1 RID: 29153
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040071E2 RID: 29154
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x040071E3 RID: 29155
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x040071E4 RID: 29156
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040071E5 RID: 29157
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x040071E6 RID: 29158
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
