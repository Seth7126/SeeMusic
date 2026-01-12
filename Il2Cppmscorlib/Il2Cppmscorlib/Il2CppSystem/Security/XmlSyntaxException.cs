using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Security
{
	// Token: 0x02000375 RID: 885
	[Serializable]
	public sealed class XmlSyntaxException : SystemException
	{
		// Token: 0x06002AD3 RID: 10963 RVA: 0x000F6104 File Offset: 0x000F4304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 591823, RefRangeEnd = 591824, XrefRangeStart = 591823, XrefRangeEnd = 591824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSyntaxException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSyntaxException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x000F6150 File Offset: 0x000F4350
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 591823, RefRangeEnd = 591824, XrefRangeStart = 591823, XrefRangeEnd = 591824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSyntaxException(int lineNumber)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lineNumber;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSyntaxException.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x000F61B0 File Offset: 0x000F43B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 591823, RefRangeEnd = 591824, XrefRangeStart = 591823, XrefRangeEnd = 591824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSyntaxException(int lineNumber, string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lineNumber;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSyntaxException.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000F6228 File Offset: 0x000F4428
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSyntaxException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSyntaxException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x000F62A8 File Offset: 0x000F44A8
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSyntaxException()
		{
			Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "XmlSyntaxException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr);
			XmlSyntaxException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr, 100669494);
			XmlSyntaxException.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr, 100669495);
			XmlSyntaxException.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr, 100669496);
			XmlSyntaxException.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSyntaxException>.NativeClassPtr, 100669497);
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x0000B268 File Offset: 0x00009468
		public XmlSyntaxException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002652 RID: 9810
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002653 RID: 9811
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04002654 RID: 9812
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0;

		// Token: 0x04002655 RID: 9813
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;
	}
}
