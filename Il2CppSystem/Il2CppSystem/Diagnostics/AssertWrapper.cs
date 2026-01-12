using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000126 RID: 294
	public class AssertWrapper : Object
	{
		// Token: 0x06001168 RID: 4456 RVA: 0x0005A82C File Offset: 0x00058A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583430, XrefRangeEnd = 583438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ShowAssert(string stackTrace, StackFrame frame, string message, string detailMessage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stackTrace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(frame);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(detailMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssertWrapper.NativeMethodInfoPtr_ShowAssert_Public_Static_Void_String_StackFrame_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x0005A8C0 File Offset: 0x00058AC0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssertWrapper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssertWrapper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssertWrapper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0005A90C File Offset: 0x00058B0C
		// Note: this type is marked as 'beforefieldinit'.
		static AssertWrapper()
		{
			Il2CppClassPointerStore<AssertWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "AssertWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssertWrapper>.NativeClassPtr);
			AssertWrapper.NativeMethodInfoPtr_ShowAssert_Public_Static_Void_String_StackFrame_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssertWrapper>.NativeClassPtr, 100665523);
			AssertWrapper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssertWrapper>.NativeClassPtr, 100665524);
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x0000257C File Offset: 0x0000077C
		public AssertWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DAA RID: 3498
		private static readonly IntPtr NativeMethodInfoPtr_ShowAssert_Public_Static_Void_String_StackFrame_String_String_0;

		// Token: 0x04000DAB RID: 3499
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
