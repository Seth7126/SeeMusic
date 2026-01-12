using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Data
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class DeletedRowInaccessibleException : DataException
	{
		// Token: 0x0600022C RID: 556 RVA: 0x0000EC20 File Offset: 0x0000CE20
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeletedRowInaccessibleException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeletedRowInaccessibleException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeletedRowInaccessibleException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000ECA0 File Offset: 0x0000CEA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680350, XrefRangeEnd = 680353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeletedRowInaccessibleException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeletedRowInaccessibleException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeletedRowInaccessibleException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000ECEC File Offset: 0x0000CEEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680353, XrefRangeEnd = 680354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeletedRowInaccessibleException(string s)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeletedRowInaccessibleException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeletedRowInaccessibleException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000ED50 File Offset: 0x0000CF50
		// Note: this type is marked as 'beforefieldinit'.
		static DeletedRowInaccessibleException()
		{
			Il2CppClassPointerStore<DeletedRowInaccessibleException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DeletedRowInaccessibleException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeletedRowInaccessibleException>.NativeClassPtr);
			DeletedRowInaccessibleException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeletedRowInaccessibleException>.NativeClassPtr, 100663627);
			DeletedRowInaccessibleException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeletedRowInaccessibleException>.NativeClassPtr, 100663628);
			DeletedRowInaccessibleException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeletedRowInaccessibleException>.NativeClassPtr, 100663629);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000EC14 File Offset: 0x0000CE14
		public DeletedRowInaccessibleException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
