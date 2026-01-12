using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.IO
{
	// Token: 0x02000765 RID: 1893
	[Serializable]
	public class PathTooLongException : IOException
	{
		// Token: 0x06005CAB RID: 23723 RVA: 0x001F957C File Offset: 0x001F777C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367205, XrefRangeEnd = 1367208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PathTooLongException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PathTooLongException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathTooLongException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CAC RID: 23724 RVA: 0x001F95C8 File Offset: 0x001F77C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367209, RefRangeEnd = 1367211, XrefRangeStart = 1367208, XrefRangeEnd = 1367209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PathTooLongException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PathTooLongException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathTooLongException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005CAD RID: 23725 RVA: 0x001F962C File Offset: 0x001F782C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PathTooLongException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PathTooLongException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathTooLongException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CAE RID: 23726 RVA: 0x001F96AC File Offset: 0x001F78AC
		// Note: this type is marked as 'beforefieldinit'.
		static PathTooLongException()
		{
			Il2CppClassPointerStore<PathTooLongException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "PathTooLongException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PathTooLongException>.NativeClassPtr);
			PathTooLongException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathTooLongException>.NativeClassPtr, 100675769);
			PathTooLongException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathTooLongException>.NativeClassPtr, 100675770);
			PathTooLongException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathTooLongException>.NativeClassPtr, 100675771);
		}

		// Token: 0x06005CAF RID: 23727 RVA: 0x001F6240 File Offset: 0x001F4440
		public PathTooLongException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004D80 RID: 19840
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004D81 RID: 19841
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004D82 RID: 19842
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
