using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020000C3 RID: 195
	[Serializable]
	public class ArrayTypeMismatchException : SystemException
	{
		// Token: 0x0600085C RID: 2140 RVA: 0x00032704 File Offset: 0x00030904
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1218895, RefRangeEnd = 1218897, XrefRangeStart = 1218892, XrefRangeEnd = 1218895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayTypeMismatchException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArrayTypeMismatchException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayTypeMismatchException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00032750 File Offset: 0x00030950
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayTypeMismatchException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArrayTypeMismatchException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayTypeMismatchException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x000327D0 File Offset: 0x000309D0
		// Note: this type is marked as 'beforefieldinit'.
		static ArrayTypeMismatchException()
		{
			Il2CppClassPointerStore<ArrayTypeMismatchException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ArrayTypeMismatchException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayTypeMismatchException>.NativeClassPtr);
			ArrayTypeMismatchException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayTypeMismatchException>.NativeClassPtr, 100664417);
			ArrayTypeMismatchException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayTypeMismatchException>.NativeClassPtr, 100664418);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0000B268 File Offset: 0x00009468
		public ArrayTypeMismatchException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
