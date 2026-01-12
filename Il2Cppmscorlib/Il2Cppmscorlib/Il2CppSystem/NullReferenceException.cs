using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x0200012C RID: 300
	[Serializable]
	public class NullReferenceException : SystemException
	{
		// Token: 0x06000EF8 RID: 3832 RVA: 0x00059D18 File Offset: 0x00057F18
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1239317, RefRangeEnd = 1239325, XrefRangeStart = 1239314, XrefRangeEnd = 1239317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullReferenceException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullReferenceException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullReferenceException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00059D64 File Offset: 0x00057F64
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1239326, RefRangeEnd = 1239332, XrefRangeStart = 1239325, XrefRangeEnd = 1239326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullReferenceException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullReferenceException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullReferenceException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00059DC8 File Offset: 0x00057FC8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullReferenceException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullReferenceException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullReferenceException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00059E48 File Offset: 0x00058048
		// Note: this type is marked as 'beforefieldinit'.
		static NullReferenceException()
		{
			Il2CppClassPointerStore<NullReferenceException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "NullReferenceException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullReferenceException>.NativeClassPtr);
			NullReferenceException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullReferenceException>.NativeClassPtr, 100665591);
			NullReferenceException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullReferenceException>.NativeClassPtr, 100665592);
			NullReferenceException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullReferenceException>.NativeClassPtr, 100665593);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0000B268 File Offset: 0x00009468
		public NullReferenceException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DDB RID: 3547
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000DDC RID: 3548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000DDD RID: 3549
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
