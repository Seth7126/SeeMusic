using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Net.Http
{
	// Token: 0x0200001C RID: 28
	public class StringContent : ByteArrayContent
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00009DF4 File Offset: 0x00007FF4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1128721, RefRangeEnd = 1128724, XrefRangeStart = 1128667, XrefRangeEnd = 1128721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringContent(string content, Encoding encoding, string mediaType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringContent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mediaType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringContent.NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00009E88 File Offset: 0x00008088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128724, XrefRangeEnd = 1128726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetByteArray(string content, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringContent.NativeMethodInfoPtr_GetByteArray_Private_Static_Il2CppStructArray_1_Byte_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00009F00 File Offset: 0x00008100
		// Note: this type is marked as 'beforefieldinit'.
		static StringContent()
		{
			Il2CppClassPointerStore<StringContent>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http", "StringContent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringContent>.NativeClassPtr);
			StringContent.NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringContent>.NativeClassPtr, 100663451);
			StringContent.NativeMethodInfoPtr_GetByteArray_Private_Static_Il2CppStructArray_1_Byte_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringContent>.NativeClassPtr, 100663452);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00009F58 File Offset: 0x00008158
		public StringContent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_String_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_GetByteArray_Private_Static_Il2CppStructArray_1_Byte_String_Encoding_0;
	}
}
