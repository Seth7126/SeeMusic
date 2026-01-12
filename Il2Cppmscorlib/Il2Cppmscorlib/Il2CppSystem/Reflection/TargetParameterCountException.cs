using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000614 RID: 1556
	[Serializable]
	public sealed class TargetParameterCountException : ApplicationException
	{
		// Token: 0x06004835 RID: 18485 RVA: 0x00185780 File Offset: 0x00183980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341834, XrefRangeEnd = 1341837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TargetParameterCountException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TargetParameterCountException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TargetParameterCountException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004836 RID: 18486 RVA: 0x001857CC File Offset: 0x001839CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341837, XrefRangeEnd = 1341838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TargetParameterCountException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TargetParameterCountException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TargetParameterCountException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x00185830 File Offset: 0x00183A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TargetParameterCountException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TargetParameterCountException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TargetParameterCountException.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004838 RID: 18488 RVA: 0x001858B0 File Offset: 0x00183AB0
		// Note: this type is marked as 'beforefieldinit'.
		static TargetParameterCountException()
		{
			Il2CppClassPointerStore<TargetParameterCountException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "TargetParameterCountException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TargetParameterCountException>.NativeClassPtr);
			TargetParameterCountException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TargetParameterCountException>.NativeClassPtr, 100672914);
			TargetParameterCountException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TargetParameterCountException>.NativeClassPtr, 100672915);
			TargetParameterCountException.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TargetParameterCountException>.NativeClassPtr, 100672916);
		}

		// Token: 0x06004839 RID: 18489 RVA: 0x000AEC6C File Offset: 0x000ACE6C
		public TargetParameterCountException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003C5D RID: 15453
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003C5E RID: 15454
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04003C5F RID: 15455
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;
	}
}
