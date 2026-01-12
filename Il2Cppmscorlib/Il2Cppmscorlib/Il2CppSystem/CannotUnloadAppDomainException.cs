using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000181 RID: 385
	[Serializable]
	public class CannotUnloadAppDomainException : SystemException
	{
		// Token: 0x06001451 RID: 5201 RVA: 0x0007C75C File Offset: 0x0007A95C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256894, XrefRangeEnd = 1256900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CannotUnloadAppDomainException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CannotUnloadAppDomainException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CannotUnloadAppDomainException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x0007C7A8 File Offset: 0x0007A9A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1256900, XrefRangeEnd = 1256904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CannotUnloadAppDomainException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CannotUnloadAppDomainException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CannotUnloadAppDomainException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x0007C80C File Offset: 0x0007AA0C
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1241161, RefRangeEnd = 1241226, XrefRangeStart = 1241161, XrefRangeEnd = 1241226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CannotUnloadAppDomainException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CannotUnloadAppDomainException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CannotUnloadAppDomainException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x0007C88C File Offset: 0x0007AA8C
		// Note: this type is marked as 'beforefieldinit'.
		static CannotUnloadAppDomainException()
		{
			Il2CppClassPointerStore<CannotUnloadAppDomainException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "CannotUnloadAppDomainException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CannotUnloadAppDomainException>.NativeClassPtr);
			CannotUnloadAppDomainException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CannotUnloadAppDomainException>.NativeClassPtr, 100666521);
			CannotUnloadAppDomainException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CannotUnloadAppDomainException>.NativeClassPtr, 100666522);
			CannotUnloadAppDomainException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CannotUnloadAppDomainException>.NativeClassPtr, 100666523);
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x0000B268 File Offset: 0x00009468
		public CannotUnloadAppDomainException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012E7 RID: 4839
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040012E8 RID: 4840
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040012E9 RID: 4841
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
