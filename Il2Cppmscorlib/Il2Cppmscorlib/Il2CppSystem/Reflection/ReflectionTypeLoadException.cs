using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200060A RID: 1546
	[Serializable]
	public sealed class ReflectionTypeLoadException : SystemException
	{
		// Token: 0x06004766 RID: 18278 RVA: 0x0018050C File Offset: 0x0017E70C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341211, XrefRangeEnd = 1341214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionTypeLoadException(Il2CppReferenceArray<Type> classes, Il2CppReferenceArray<Exception> exceptions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(classes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exceptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionTypeLoadException.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004767 RID: 18279 RVA: 0x00180588 File Offset: 0x0017E788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341214, XrefRangeEnd = 1341234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionTypeLoadException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionTypeLoadException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004768 RID: 18280 RVA: 0x00180608 File Offset: 0x0017E808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341234, XrefRangeEnd = 1341250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionTypeLoadException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x06004769 RID: 18281 RVA: 0x00180680 File Offset: 0x0017E880
		public unsafe Il2CppReferenceArray<Exception> LoaderExceptions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionTypeLoadException.NativeMethodInfoPtr_get_LoaderExceptions_Public_get_Il2CppReferenceArray_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Exception>>(intPtr3) : null;
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x0600476A RID: 18282 RVA: 0x001806D8 File Offset: 0x0017E8D8
		public unsafe override string Message
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341250, XrefRangeEnd = 1341251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionTypeLoadException.NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x00180724 File Offset: 0x0017E924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341251, XrefRangeEnd = 1341252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionTypeLoadException.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600476C RID: 18284 RVA: 0x00180770 File Offset: 0x0017E970
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1341263, RefRangeEnd = 1341265, XrefRangeStart = 1341252, XrefRangeEnd = 1341263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(bool isMessage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isMessage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionTypeLoadException.NativeMethodInfoPtr_CreateString_Private_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600476D RID: 18285 RVA: 0x001807D0 File Offset: 0x0017E9D0
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionTypeLoadException()
		{
			Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "ReflectionTypeLoadException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr);
			ReflectionTypeLoadException.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, "<Types>k__BackingField");
			ReflectionTypeLoadException.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Exception_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, "<LoaderExceptions>k__BackingField");
			ReflectionTypeLoadException.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, 100672742);
			ReflectionTypeLoadException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, 100672743);
			ReflectionTypeLoadException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, 100672744);
			ReflectionTypeLoadException.NativeMethodInfoPtr_get_LoaderExceptions_Public_get_Il2CppReferenceArray_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, 100672745);
			ReflectionTypeLoadException.NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, 100672746);
			ReflectionTypeLoadException.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, 100672747);
			ReflectionTypeLoadException.NativeMethodInfoPtr_CreateString_Private_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionTypeLoadException>.NativeClassPtr, 100672748);
		}

		// Token: 0x0600476E RID: 18286 RVA: 0x0000B268 File Offset: 0x00009468
		public ReflectionTypeLoadException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x0600476F RID: 18287 RVA: 0x001808B4 File Offset: 0x0017EAB4
		// (set) Token: 0x06004770 RID: 18288 RVA: 0x001808E8 File Offset: 0x0017EAE8
		public unsafe Il2CppReferenceArray<Type> field_Private_Il2CppReferenceArray_1_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionTypeLoadException.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionTypeLoadException.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06004771 RID: 18289 RVA: 0x00180910 File Offset: 0x0017EB10
		// (set) Token: 0x06004772 RID: 18290 RVA: 0x00180944 File Offset: 0x0017EB44
		public unsafe Il2CppReferenceArray<Exception> field_Private_Il2CppReferenceArray_1_Exception_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionTypeLoadException.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Exception_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Exception>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionTypeLoadException.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Exception_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003BAA RID: 15274
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04003BAB RID: 15275
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Exception_0;

		// Token: 0x04003BAC RID: 15276
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Exception_0;

		// Token: 0x04003BAD RID: 15277
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003BAE RID: 15278
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003BAF RID: 15279
		private static readonly IntPtr NativeMethodInfoPtr_get_LoaderExceptions_Public_get_Il2CppReferenceArray_1_Exception_0;

		// Token: 0x04003BB0 RID: 15280
		private static readonly IntPtr NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0;

		// Token: 0x04003BB1 RID: 15281
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04003BB2 RID: 15282
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_Boolean_0;
	}
}
