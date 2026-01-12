using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.IO
{
	// Token: 0x02000762 RID: 1890
	[Serializable]
	public class IOException : SystemException
	{
		// Token: 0x06005C4A RID: 23626 RVA: 0x001F7014 File Offset: 0x001F5214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366572, XrefRangeEnd = 1366575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IOException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IOException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C4B RID: 23627 RVA: 0x001F7060 File Offset: 0x001F5260
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1366576, RefRangeEnd = 1366588, XrefRangeStart = 1366575, XrefRangeEnd = 1366576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IOException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IOException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005C4C RID: 23628 RVA: 0x001F70C4 File Offset: 0x001F52C4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1334055, RefRangeEnd = 1334066, XrefRangeStart = 1334055, XrefRangeEnd = 1334066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IOException(string message, int hresult)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IOException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hresult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOException.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C4D RID: 23629 RVA: 0x001F713C File Offset: 0x001F533C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1366589, RefRangeEnd = 1366594, XrefRangeStart = 1366588, XrefRangeEnd = 1366589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IOException(string message, Exception innerException)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IOException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C4E RID: 23630 RVA: 0x001F71B8 File Offset: 0x001F53B8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IOException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IOException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C4F RID: 23631 RVA: 0x001F7238 File Offset: 0x001F5438
		// Note: this type is marked as 'beforefieldinit'.
		static IOException()
		{
			Il2CppClassPointerStore<IOException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "IOException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IOException>.NativeClassPtr);
			IOException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOException>.NativeClassPtr, 100675701);
			IOException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOException>.NativeClassPtr, 100675702);
			IOException.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOException>.NativeClassPtr, 100675703);
			IOException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOException>.NativeClassPtr, 100675704);
			IOException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOException>.NativeClassPtr, 100675705);
		}

		// Token: 0x06005C50 RID: 23632 RVA: 0x0000B268 File Offset: 0x00009468
		public IOException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004D31 RID: 19761
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004D32 RID: 19762
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004D33 RID: 19763
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x04004D34 RID: 19764
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;

		// Token: 0x04004D35 RID: 19765
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
