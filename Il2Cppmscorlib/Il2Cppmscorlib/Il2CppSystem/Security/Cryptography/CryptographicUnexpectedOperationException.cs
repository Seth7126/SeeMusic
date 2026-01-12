using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003A0 RID: 928
	[Serializable]
	public class CryptographicUnexpectedOperationException : CryptographicException
	{
		// Token: 0x06002D1B RID: 11547 RVA: 0x001008B8 File Offset: 0x000FEAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312203, XrefRangeEnd = 1312209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CryptographicUnexpectedOperationException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptographicUnexpectedOperationException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptographicUnexpectedOperationException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x00100904 File Offset: 0x000FEB04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1312212, RefRangeEnd = 1312213, XrefRangeStart = 1312209, XrefRangeEnd = 1312212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CryptographicUnexpectedOperationException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptographicUnexpectedOperationException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptographicUnexpectedOperationException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x00100968 File Offset: 0x000FEB68
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CryptographicUnexpectedOperationException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CryptographicUnexpectedOperationException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptographicUnexpectedOperationException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x001009E8 File Offset: 0x000FEBE8
		// Note: this type is marked as 'beforefieldinit'.
		static CryptographicUnexpectedOperationException()
		{
			Il2CppClassPointerStore<CryptographicUnexpectedOperationException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "CryptographicUnexpectedOperationException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptographicUnexpectedOperationException>.NativeClassPtr);
			CryptographicUnexpectedOperationException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptographicUnexpectedOperationException>.NativeClassPtr, 100669720);
			CryptographicUnexpectedOperationException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptographicUnexpectedOperationException>.NativeClassPtr, 100669721);
			CryptographicUnexpectedOperationException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptographicUnexpectedOperationException>.NativeClassPtr, 100669722);
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x00100A54 File Offset: 0x000FEC54
		public CryptographicUnexpectedOperationException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027E7 RID: 10215
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040027E8 RID: 10216
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040027E9 RID: 10217
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
