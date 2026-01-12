using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x02000291 RID: 657
	[Serializable]
	public class InvalidEnumArgumentException : ArgumentException
	{
		// Token: 0x06002707 RID: 9991 RVA: 0x000C2270 File Offset: 0x000C0470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606353, XrefRangeEnd = 606354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InvalidEnumArgumentException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InvalidEnumArgumentException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x000C22BC File Offset: 0x000C04BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 606355, RefRangeEnd = 606356, XrefRangeStart = 606354, XrefRangeEnd = 606355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InvalidEnumArgumentException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InvalidEnumArgumentException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x000C2320 File Offset: 0x000C0520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606356, XrefRangeEnd = 606365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InvalidEnumArgumentException(string argumentName, int invalidValue, Type enumClass)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(argumentName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invalidValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumClass);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InvalidEnumArgumentException.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x000C23B0 File Offset: 0x000C05B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606365, XrefRangeEnd = 606366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InvalidEnumArgumentException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InvalidEnumArgumentException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x000C2430 File Offset: 0x000C0630
		// Note: this type is marked as 'beforefieldinit'.
		static InvalidEnumArgumentException()
		{
			Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "InvalidEnumArgumentException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr);
			InvalidEnumArgumentException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr, 100667918);
			InvalidEnumArgumentException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr, 100667919);
			InvalidEnumArgumentException.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr, 100667920);
			InvalidEnumArgumentException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InvalidEnumArgumentException>.NativeClassPtr, 100667921);
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x000C24B0 File Offset: 0x000C06B0
		public InvalidEnumArgumentException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001F08 RID: 7944
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001F09 RID: 7945
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001F0A RID: 7946
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Type_0;

		// Token: 0x04001F0B RID: 7947
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
