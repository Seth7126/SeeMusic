using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000167 RID: 359
	[Serializable]
	public class UnauthorizedAccessException : SystemException
	{
		// Token: 0x0600130C RID: 4876 RVA: 0x00073E7C File Offset: 0x0007207C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1253702, RefRangeEnd = 1253703, XrefRangeStart = 1253696, XrefRangeEnd = 1253702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnauthorizedAccessException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnauthorizedAccessException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnauthorizedAccessException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00073EC8 File Offset: 0x000720C8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1253707, RefRangeEnd = 1253714, XrefRangeStart = 1253703, XrefRangeEnd = 1253707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnauthorizedAccessException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnauthorizedAccessException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnauthorizedAccessException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00073F2C File Offset: 0x0007212C
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1241161, RefRangeEnd = 1241226, XrefRangeStart = 1241161, XrefRangeEnd = 1241226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnauthorizedAccessException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnauthorizedAccessException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnauthorizedAccessException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00073FAC File Offset: 0x000721AC
		// Note: this type is marked as 'beforefieldinit'.
		static UnauthorizedAccessException()
		{
			Il2CppClassPointerStore<UnauthorizedAccessException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "UnauthorizedAccessException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnauthorizedAccessException>.NativeClassPtr);
			UnauthorizedAccessException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnauthorizedAccessException>.NativeClassPtr, 100666313);
			UnauthorizedAccessException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnauthorizedAccessException>.NativeClassPtr, 100666314);
			UnauthorizedAccessException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnauthorizedAccessException>.NativeClassPtr, 100666315);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x0000B268 File Offset: 0x00009468
		public UnauthorizedAccessException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001148 RID: 4424
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001149 RID: 4425
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400114A RID: 4426
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
