using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020000A5 RID: 165
	[Serializable]
	public class AccessViolationException : SystemException
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x0002BCB8 File Offset: 0x00029EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216659, XrefRangeEnd = 1216662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AccessViolationException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AccessViolationException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessViolationException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0002BD04 File Offset: 0x00029F04
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AccessViolationException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AccessViolationException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AccessViolationException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0002BD84 File Offset: 0x00029F84
		// Note: this type is marked as 'beforefieldinit'.
		static AccessViolationException()
		{
			Il2CppClassPointerStore<AccessViolationException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "AccessViolationException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AccessViolationException>.NativeClassPtr);
			AccessViolationException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessViolationException>.NativeClassPtr, 100664296);
			AccessViolationException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AccessViolationException>.NativeClassPtr, 100664297);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0000B268 File Offset: 0x00009468
		public AccessViolationException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
