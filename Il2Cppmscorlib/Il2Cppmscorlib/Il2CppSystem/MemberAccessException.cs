using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000118 RID: 280
	[Serializable]
	public class MemberAccessException : SystemException
	{
		// Token: 0x06000E98 RID: 3736 RVA: 0x000578D0 File Offset: 0x00055AD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236029, XrefRangeEnd = 1236032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberAccessException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberAccessException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberAccessException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0005791C File Offset: 0x00055B1C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1236033, RefRangeEnd = 1236042, XrefRangeStart = 1236032, XrefRangeEnd = 1236033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberAccessException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberAccessException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberAccessException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x00057980 File Offset: 0x00055B80
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberAccessException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberAccessException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberAccessException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00057A00 File Offset: 0x00055C00
		// Note: this type is marked as 'beforefieldinit'.
		static MemberAccessException()
		{
			Il2CppClassPointerStore<MemberAccessException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MemberAccessException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberAccessException>.NativeClassPtr);
			MemberAccessException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberAccessException>.NativeClassPtr, 100665531);
			MemberAccessException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberAccessException>.NativeClassPtr, 100665532);
			MemberAccessException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberAccessException>.NativeClassPtr, 100665533);
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0000B268 File Offset: 0x00009468
		public MemberAccessException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D90 RID: 3472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D91 RID: 3473
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000D92 RID: 3474
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
