using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000158 RID: 344
	[Serializable]
	public class TimeoutException : SystemException
	{
		// Token: 0x0600118F RID: 4495 RVA: 0x00069700 File Offset: 0x00067900
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1245382, RefRangeEnd = 1245383, XrefRangeStart = 1245376, XrefRangeEnd = 1245382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeoutException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeoutException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeoutException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x0006974C File Offset: 0x0006794C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1245387, RefRangeEnd = 1245388, XrefRangeStart = 1245383, XrefRangeEnd = 1245387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeoutException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeoutException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeoutException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x000697B0 File Offset: 0x000679B0
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1241161, RefRangeEnd = 1241226, XrefRangeStart = 1241161, XrefRangeEnd = 1241226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeoutException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeoutException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeoutException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x00069830 File Offset: 0x00067A30
		// Note: this type is marked as 'beforefieldinit'.
		static TimeoutException()
		{
			Il2CppClassPointerStore<TimeoutException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TimeoutException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeoutException>.NativeClassPtr);
			TimeoutException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeoutException>.NativeClassPtr, 100666011);
			TimeoutException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeoutException>.NativeClassPtr, 100666012);
			TimeoutException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeoutException>.NativeClassPtr, 100666013);
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x0000B268 File Offset: 0x00009468
		public TimeoutException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000FE6 RID: 4070
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000FE7 RID: 4071
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000FE8 RID: 4072
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
