using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000250 RID: 592
	[Serializable]
	public class LockRecursionException : Exception
	{
		// Token: 0x06001CFE RID: 7422 RVA: 0x000AE008 File Offset: 0x000AC208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289098, XrefRangeEnd = 1289102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LockRecursionException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockRecursionException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockRecursionException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x000AE054 File Offset: 0x000AC254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289102, XrefRangeEnd = 1289106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LockRecursionException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockRecursionException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockRecursionException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x000AE0B8 File Offset: 0x000AC2B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289106, XrefRangeEnd = 1289110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LockRecursionException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockRecursionException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockRecursionException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x000AE138 File Offset: 0x000AC338
		// Note: this type is marked as 'beforefieldinit'.
		static LockRecursionException()
		{
			Il2CppClassPointerStore<LockRecursionException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "LockRecursionException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LockRecursionException>.NativeClassPtr);
			LockRecursionException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockRecursionException>.NativeClassPtr, 100667787);
			LockRecursionException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockRecursionException>.NativeClassPtr, 100667788);
			LockRecursionException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockRecursionException>.NativeClassPtr, 100667789);
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x0003029C File Offset: 0x0002E49C
		public LockRecursionException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001C94 RID: 7316
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001C95 RID: 7317
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001C96 RID: 7318
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
