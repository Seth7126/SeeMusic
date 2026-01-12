using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Buffers.Text
{
	// Token: 0x02000754 RID: 1876
	public static class FormattingHelpers : Object
	{
		// Token: 0x06005BE0 RID: 23520 RVA: 0x001F49A8 File Offset: 0x001F2BA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1365957, RefRangeEnd = 1365961, XrefRangeStart = 1365956, XrefRangeEnd = 1365957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CountDigits(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattingHelpers.NativeMethodInfoPtr_CountDigits_Public_Static_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BE1 RID: 23521 RVA: 0x001F49FC File Offset: 0x001F2BFC
		[CallerCount(0)]
		public unsafe static int CountDigits(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattingHelpers.NativeMethodInfoPtr_CountDigits_Public_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BE2 RID: 23522 RVA: 0x001F4A50 File Offset: 0x001F2C50
		[CallerCount(0)]
		public unsafe static int CountHexDigits(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormattingHelpers.NativeMethodInfoPtr_CountHexDigits_Public_Static_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BE3 RID: 23523 RVA: 0x001F4AA4 File Offset: 0x001F2CA4
		// Note: this type is marked as 'beforefieldinit'.
		static FormattingHelpers()
		{
			Il2CppClassPointerStore<FormattingHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers.Text", "FormattingHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormattingHelpers>.NativeClassPtr);
			FormattingHelpers.NativeMethodInfoPtr_CountDigits_Public_Static_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattingHelpers>.NativeClassPtr, 100675626);
			FormattingHelpers.NativeMethodInfoPtr_CountDigits_Public_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattingHelpers>.NativeClassPtr, 100675627);
			FormattingHelpers.NativeMethodInfoPtr_CountHexDigits_Public_Static_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormattingHelpers>.NativeClassPtr, 100675628);
		}

		// Token: 0x06005BE4 RID: 23524 RVA: 0x0000215C File Offset: 0x0000035C
		public FormattingHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004CC3 RID: 19651
		private static readonly IntPtr NativeMethodInfoPtr_CountDigits_Public_Static_Int32_UInt64_0;

		// Token: 0x04004CC4 RID: 19652
		private static readonly IntPtr NativeMethodInfoPtr_CountDigits_Public_Static_Int32_UInt32_0;

		// Token: 0x04004CC5 RID: 19653
		private static readonly IntPtr NativeMethodInfoPtr_CountHexDigits_Public_Static_Int32_UInt64_0;
	}
}
