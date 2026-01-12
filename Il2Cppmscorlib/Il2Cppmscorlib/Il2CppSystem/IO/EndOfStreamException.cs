using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.IO
{
	// Token: 0x0200075A RID: 1882
	[Serializable]
	public class EndOfStreamException : IOException
	{
		// Token: 0x06005C20 RID: 23584 RVA: 0x001F624C File Offset: 0x001F444C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366400, XrefRangeEnd = 1366403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndOfStreamException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndOfStreamException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndOfStreamException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C21 RID: 23585 RVA: 0x001F6298 File Offset: 0x001F4498
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1366404, RefRangeEnd = 1366406, XrefRangeStart = 1366403, XrefRangeEnd = 1366404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndOfStreamException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndOfStreamException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndOfStreamException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005C22 RID: 23586 RVA: 0x001F62FC File Offset: 0x001F44FC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndOfStreamException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndOfStreamException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndOfStreamException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C23 RID: 23587 RVA: 0x001F637C File Offset: 0x001F457C
		// Note: this type is marked as 'beforefieldinit'.
		static EndOfStreamException()
		{
			Il2CppClassPointerStore<EndOfStreamException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "EndOfStreamException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndOfStreamException>.NativeClassPtr);
			EndOfStreamException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndOfStreamException>.NativeClassPtr, 100675675);
			EndOfStreamException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndOfStreamException>.NativeClassPtr, 100675676);
			EndOfStreamException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndOfStreamException>.NativeClassPtr, 100675677);
		}

		// Token: 0x06005C24 RID: 23588 RVA: 0x001F6240 File Offset: 0x001F4440
		public EndOfStreamException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004CF9 RID: 19705
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004CFA RID: 19706
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004CFB RID: 19707
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
