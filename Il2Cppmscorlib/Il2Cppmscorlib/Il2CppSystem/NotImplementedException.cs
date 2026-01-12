using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x0200012A RID: 298
	[Serializable]
	public class NotImplementedException : SystemException
	{
		// Token: 0x06000EED RID: 3821 RVA: 0x00059950 File Offset: 0x00057B50
		[CallerCount(203)]
		[CachedScanResults(RefRangeStart = 1236446, RefRangeEnd = 1236649, XrefRangeStart = 1236443, XrefRangeEnd = 1236446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotImplementedException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotImplementedException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotImplementedException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0005999C File Offset: 0x00057B9C
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 1236650, RefRangeEnd = 1236681, XrefRangeStart = 1236649, XrefRangeEnd = 1236650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotImplementedException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotImplementedException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotImplementedException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00059A00 File Offset: 0x00057C00
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotImplementedException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotImplementedException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotImplementedException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00059A80 File Offset: 0x00057C80
		// Note: this type is marked as 'beforefieldinit'.
		static NotImplementedException()
		{
			Il2CppClassPointerStore<NotImplementedException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "NotImplementedException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotImplementedException>.NativeClassPtr);
			NotImplementedException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotImplementedException>.NativeClassPtr, 100665584);
			NotImplementedException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotImplementedException>.NativeClassPtr, 100665585);
			NotImplementedException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotImplementedException>.NativeClassPtr, 100665586);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0000B268 File Offset: 0x00009468
		public NotImplementedException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DD4 RID: 3540
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000DD5 RID: 3541
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000DD6 RID: 3542
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
