using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Data
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class DataException : SystemException
	{
		// Token: 0x06000221 RID: 545 RVA: 0x0000E840 File Offset: 0x0000CA40
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000E8C0 File Offset: 0x0000CAC0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 680291, RefRangeEnd = 680294, XrefRangeStart = 680288, XrefRangeEnd = 680291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000E90C File Offset: 0x0000CB0C
		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 680295, RefRangeEnd = 680346, XrefRangeStart = 680294, XrefRangeEnd = 680295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataException(string s)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000E970 File Offset: 0x0000CB70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584215, RefRangeEnd = 584216, XrefRangeStart = 584215, XrefRangeEnd = 584216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataException(string s, Exception innerException)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000E9EC File Offset: 0x0000CBEC
		// Note: this type is marked as 'beforefieldinit'.
		static DataException()
		{
			Il2CppClassPointerStore<DataException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataException>.NativeClassPtr);
			DataException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataException>.NativeClassPtr, 100663620);
			DataException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataException>.NativeClassPtr, 100663621);
			DataException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataException>.NativeClassPtr, 100663622);
			DataException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataException>.NativeClassPtr, 100663623);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000EA6C File Offset: 0x0000CC6C
		public DataException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;
	}
}
