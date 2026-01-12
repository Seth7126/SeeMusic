using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x0200013D RID: 317
	[Serializable]
	public class RankException : SystemException
	{
		// Token: 0x0600100A RID: 4106 RVA: 0x00060DB4 File Offset: 0x0005EFB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241708, XrefRangeEnd = 1241714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RankException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RankException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RankException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x00060E00 File Offset: 0x0005F000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241714, XrefRangeEnd = 1241718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RankException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RankException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RankException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x00060E64 File Offset: 0x0005F064
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1241161, RefRangeEnd = 1241226, XrefRangeStart = 1241161, XrefRangeEnd = 1241226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RankException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RankException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RankException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x00060EE4 File Offset: 0x0005F0E4
		// Note: this type is marked as 'beforefieldinit'.
		static RankException()
		{
			Il2CppClassPointerStore<RankException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "RankException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RankException>.NativeClassPtr);
			RankException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RankException>.NativeClassPtr, 100665767);
			RankException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RankException>.NativeClassPtr, 100665768);
			RankException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RankException>.NativeClassPtr, 100665769);
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x0000B268 File Offset: 0x00009468
		public RankException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000EB2 RID: 3762
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000EB3 RID: 3763
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000EB4 RID: 3764
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
