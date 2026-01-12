using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000108 RID: 264
	[Serializable]
	public sealed class InsufficientExecutionStackException : SystemException
	{
		// Token: 0x06000D8C RID: 3468 RVA: 0x0005137C File Offset: 0x0004F57C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230611, XrefRangeEnd = 1230614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InsufficientExecutionStackException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InsufficientExecutionStackException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InsufficientExecutionStackException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x000513C8 File Offset: 0x0004F5C8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InsufficientExecutionStackException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InsufficientExecutionStackException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InsufficientExecutionStackException.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00051448 File Offset: 0x0004F648
		// Note: this type is marked as 'beforefieldinit'.
		static InsufficientExecutionStackException()
		{
			Il2CppClassPointerStore<InsufficientExecutionStackException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "InsufficientExecutionStackException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InsufficientExecutionStackException>.NativeClassPtr);
			InsufficientExecutionStackException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InsufficientExecutionStackException>.NativeClassPtr, 100665330);
			InsufficientExecutionStackException.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InsufficientExecutionStackException>.NativeClassPtr, 100665331);
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0000B268 File Offset: 0x00009468
		public InsufficientExecutionStackException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CA4 RID: 3236
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000CA5 RID: 3237
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;
	}
}
