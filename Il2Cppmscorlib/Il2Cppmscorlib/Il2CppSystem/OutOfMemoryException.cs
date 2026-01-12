using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000185 RID: 389
	[Serializable]
	public class OutOfMemoryException : SystemException
	{
		// Token: 0x0600147C RID: 5244 RVA: 0x0007D4E4 File Offset: 0x0007B6E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1257099, RefRangeEnd = 1257100, XrefRangeStart = 1257093, XrefRangeEnd = 1257099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OutOfMemoryException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OutOfMemoryException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OutOfMemoryException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0007D530 File Offset: 0x0007B730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1257100, XrefRangeEnd = 1257104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OutOfMemoryException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OutOfMemoryException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OutOfMemoryException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x0007D594 File Offset: 0x0007B794
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1241161, RefRangeEnd = 1241226, XrefRangeStart = 1241161, XrefRangeEnd = 1241226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OutOfMemoryException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OutOfMemoryException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OutOfMemoryException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x0007D614 File Offset: 0x0007B814
		// Note: this type is marked as 'beforefieldinit'.
		static OutOfMemoryException()
		{
			Il2CppClassPointerStore<OutOfMemoryException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "OutOfMemoryException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OutOfMemoryException>.NativeClassPtr);
			OutOfMemoryException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OutOfMemoryException>.NativeClassPtr, 100666542);
			OutOfMemoryException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OutOfMemoryException>.NativeClassPtr, 100666543);
			OutOfMemoryException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OutOfMemoryException>.NativeClassPtr, 100666544);
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x0000B268 File Offset: 0x00009468
		public OutOfMemoryException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001303 RID: 4867
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001304 RID: 4868
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001305 RID: 4869
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
