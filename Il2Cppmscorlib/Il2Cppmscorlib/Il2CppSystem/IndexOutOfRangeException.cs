using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000107 RID: 263
	[Serializable]
	public sealed class IndexOutOfRangeException : SystemException
	{
		// Token: 0x06000D87 RID: 3463 RVA: 0x000511E0 File Offset: 0x0004F3E0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1230571, RefRangeEnd = 1230582, XrefRangeStart = 1230568, XrefRangeEnd = 1230571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IndexOutOfRangeException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexOutOfRangeException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexOutOfRangeException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0005122C File Offset: 0x0004F42C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1230583, RefRangeEnd = 1230611, XrefRangeStart = 1230582, XrefRangeEnd = 1230583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IndexOutOfRangeException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexOutOfRangeException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexOutOfRangeException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00051290 File Offset: 0x0004F490
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IndexOutOfRangeException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexOutOfRangeException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexOutOfRangeException.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00051310 File Offset: 0x0004F510
		// Note: this type is marked as 'beforefieldinit'.
		static IndexOutOfRangeException()
		{
			Il2CppClassPointerStore<IndexOutOfRangeException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "IndexOutOfRangeException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IndexOutOfRangeException>.NativeClassPtr);
			IndexOutOfRangeException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexOutOfRangeException>.NativeClassPtr, 100665327);
			IndexOutOfRangeException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexOutOfRangeException>.NativeClassPtr, 100665328);
			IndexOutOfRangeException.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexOutOfRangeException>.NativeClassPtr, 100665329);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0000B268 File Offset: 0x00009468
		public IndexOutOfRangeException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CA1 RID: 3233
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000CA2 RID: 3234
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000CA3 RID: 3235
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;
	}
}
