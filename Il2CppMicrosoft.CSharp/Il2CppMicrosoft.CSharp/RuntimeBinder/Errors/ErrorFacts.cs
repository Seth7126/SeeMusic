using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000DB RID: 219
	public static class ErrorFacts : Object
	{
		// Token: 0x06000AD9 RID: 2777 RVA: 0x0004096C File Offset: 0x0003EB6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975948, RefRangeEnd = 975949, XrefRangeStart = 975888, XrefRangeEnd = 975948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessage(ErrorCode code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorFacts.NativeMethodInfoPtr_GetMessage_Public_Static_String_ErrorCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000409BC File Offset: 0x0003EBBC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 975952, RefRangeEnd = 975966, XrefRangeStart = 975949, XrefRangeEnd = 975952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessage(MessageID id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorFacts.NativeMethodInfoPtr_GetMessage_Public_Static_String_MessageID_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00040A0C File Offset: 0x0003EC0C
		// Note: this type is marked as 'beforefieldinit'.
		static ErrorFacts()
		{
			Il2CppClassPointerStore<ErrorFacts>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "ErrorFacts");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrorFacts>.NativeClassPtr);
			ErrorFacts.NativeMethodInfoPtr_GetMessage_Public_Static_String_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorFacts>.NativeClassPtr, 100664842);
			ErrorFacts.NativeMethodInfoPtr_GetMessage_Public_Static_String_MessageID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorFacts>.NativeClassPtr, 100664843);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x000020F4 File Offset: 0x000002F4
		public ErrorFacts(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B40 RID: 2880
		private static readonly IntPtr NativeMethodInfoPtr_GetMessage_Public_Static_String_ErrorCode_0;

		// Token: 0x04000B41 RID: 2881
		private static readonly IntPtr NativeMethodInfoPtr_GetMessage_Public_Static_String_MessageID_0;
	}
}
