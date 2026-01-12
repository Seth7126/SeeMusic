using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000174 RID: 372
	public static class FixedBufferExtensions : Object
	{
		// Token: 0x060013F7 RID: 5111 RVA: 0x0007AA88 File Offset: 0x00078C88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1255818, RefRangeEnd = 1255820, XrefRangeStart = 1255810, XrefRangeEnd = 1255818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetStringFromFixedBuffer(this ReadOnlySpan<char> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedBufferExtensions.NativeMethodInfoPtr_GetStringFromFixedBuffer_Internal_Static_String_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0007AAE0 File Offset: 0x00078CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1255820, XrefRangeEnd = 1255824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetFixedBufferStringLength(this ReadOnlySpan<char> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedBufferExtensions.NativeMethodInfoPtr_GetFixedBufferStringLength_Internal_Static_Int32_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x0007AB40 File Offset: 0x00078D40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1255830, RefRangeEnd = 1255832, XrefRangeStart = 1255824, XrefRangeEnd = 1255830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FixedBufferEqualsString(this ReadOnlySpan<char> span, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedBufferExtensions.NativeMethodInfoPtr_FixedBufferEqualsString_Internal_Static_Boolean_ReadOnlySpan_1_Char_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0007ABB8 File Offset: 0x00078DB8
		// Note: this type is marked as 'beforefieldinit'.
		static FixedBufferExtensions()
		{
			Il2CppClassPointerStore<FixedBufferExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "FixedBufferExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FixedBufferExtensions>.NativeClassPtr);
			FixedBufferExtensions.NativeMethodInfoPtr_GetStringFromFixedBuffer_Internal_Static_String_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedBufferExtensions>.NativeClassPtr, 100666455);
			FixedBufferExtensions.NativeMethodInfoPtr_GetFixedBufferStringLength_Internal_Static_Int32_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedBufferExtensions>.NativeClassPtr, 100666456);
			FixedBufferExtensions.NativeMethodInfoPtr_FixedBufferEqualsString_Internal_Static_Boolean_ReadOnlySpan_1_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedBufferExtensions>.NativeClassPtr, 100666457);
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x0000215C File Offset: 0x0000035C
		public FixedBufferExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011F3 RID: 4595
		private static readonly IntPtr NativeMethodInfoPtr_GetStringFromFixedBuffer_Internal_Static_String_ReadOnlySpan_1_Char_0;

		// Token: 0x040011F4 RID: 4596
		private static readonly IntPtr NativeMethodInfoPtr_GetFixedBufferStringLength_Internal_Static_Int32_ReadOnlySpan_1_Char_0;

		// Token: 0x040011F5 RID: 4597
		private static readonly IntPtr NativeMethodInfoPtr_FixedBufferEqualsString_Internal_Static_Boolean_ReadOnlySpan_1_Char_String_0;
	}
}
