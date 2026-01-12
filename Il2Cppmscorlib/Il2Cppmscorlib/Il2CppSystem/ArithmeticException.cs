using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020000C0 RID: 192
	[Serializable]
	public class ArithmeticException : SystemException
	{
		// Token: 0x06000821 RID: 2081 RVA: 0x00031160 File Offset: 0x0002F360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1218789, XrefRangeEnd = 1218792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArithmeticException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArithmeticException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x000311AC File Offset: 0x0002F3AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1218793, RefRangeEnd = 1218797, XrefRangeStart = 1218792, XrefRangeEnd = 1218793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArithmeticException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArithmeticException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00031210 File Offset: 0x0002F410
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1218798, RefRangeEnd = 1218799, XrefRangeStart = 1218797, XrefRangeEnd = 1218798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArithmeticException(string message, Exception innerException)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArithmeticException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0003128C File Offset: 0x0002F48C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArithmeticException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArithmeticException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0003130C File Offset: 0x0002F50C
		// Note: this type is marked as 'beforefieldinit'.
		static ArithmeticException()
		{
			Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ArithmeticException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr);
			ArithmeticException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr, 100664381);
			ArithmeticException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr, 100664382);
			ArithmeticException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr, 100664383);
			ArithmeticException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArithmeticException>.NativeClassPtr, 100664384);
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0000B268 File Offset: 0x00009468
		public ArithmeticException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;

		// Token: 0x04000769 RID: 1897
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
