using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200057D RID: 1405
	[Serializable]
	public sealed class RuntimeWrappedException : Exception
	{
		// Token: 0x0600435F RID: 17247 RVA: 0x0016C064 File Offset: 0x0016A264
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1336265, RefRangeEnd = 1336266, XrefRangeStart = 1336258, XrefRangeEnd = 1336265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeWrappedException(Object thrownObject)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thrownObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeWrappedException.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004360 RID: 17248 RVA: 0x0016C0C8 File Offset: 0x0016A2C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336266, XrefRangeEnd = 1336281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeWrappedException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeWrappedException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x0016C148 File Offset: 0x0016A348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336281, XrefRangeEnd = 1336291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeWrappedException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06004362 RID: 17250 RVA: 0x0016C1C0 File Offset: 0x0016A3C0
		public unsafe Object WrappedException
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeWrappedException.NativeMethodInfoPtr_get_WrappedException_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004363 RID: 17251 RVA: 0x0016C218 File Offset: 0x0016A418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336291, XrefRangeEnd = 1336294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeWrappedException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeWrappedException.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004364 RID: 17252 RVA: 0x0016C264 File Offset: 0x0016A464
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeWrappedException()
		{
			Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "RuntimeWrappedException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr);
			RuntimeWrappedException.NativeFieldInfoPtr__wrappedException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr, "_wrappedException");
			RuntimeWrappedException.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr, 100672242);
			RuntimeWrappedException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr, 100672243);
			RuntimeWrappedException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr, 100672244);
			RuntimeWrappedException.NativeMethodInfoPtr_get_WrappedException_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr, 100672245);
			RuntimeWrappedException.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeWrappedException>.NativeClassPtr, 100672246);
		}

		// Token: 0x06004365 RID: 17253 RVA: 0x0003029C File Offset: 0x0002E49C
		public RuntimeWrappedException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06004366 RID: 17254 RVA: 0x0016C30C File Offset: 0x0016A50C
		// (set) Token: 0x06004367 RID: 17255 RVA: 0x0016C340 File Offset: 0x0016A540
		public unsafe Object _wrappedException
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeWrappedException.NativeFieldInfoPtr__wrappedException);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeWrappedException.NativeFieldInfoPtr__wrappedException), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003857 RID: 14423
		private static readonly IntPtr NativeFieldInfoPtr__wrappedException;

		// Token: 0x04003858 RID: 14424
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

		// Token: 0x04003859 RID: 14425
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400385A RID: 14426
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400385B RID: 14427
		private static readonly IntPtr NativeMethodInfoPtr_get_WrappedException_Public_get_Object_0;

		// Token: 0x0400385C RID: 14428
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
