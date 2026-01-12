using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020000FE RID: 254
	public static class StackFrameExtensions : Object
	{
		// Token: 0x06000D7C RID: 3452 RVA: 0x00045308 File Offset: 0x00043508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577530, XrefRangeEnd = 577534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasNativeImage(this StackFrame stackFrame)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stackFrame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrameExtensions.NativeMethodInfoPtr_HasNativeImage_Public_Static_Boolean_StackFrame_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00045360 File Offset: 0x00043560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577534, XrefRangeEnd = 577536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasMethod(this StackFrame stackFrame)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stackFrame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrameExtensions.NativeMethodInfoPtr_HasMethod_Public_Static_Boolean_StackFrame_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x000453B8 File Offset: 0x000435B8
		[CallerCount(0)]
		public unsafe static bool HasILOffset(this StackFrame stackFrame)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stackFrame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrameExtensions.NativeMethodInfoPtr_HasILOffset_Public_Static_Boolean_StackFrame_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x00045410 File Offset: 0x00043610
		[CallerCount(0)]
		public unsafe static bool HasSource(this StackFrame stackFrame)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stackFrame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrameExtensions.NativeMethodInfoPtr_HasSource_Public_Static_Boolean_StackFrame_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00045468 File Offset: 0x00043668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577536, XrefRangeEnd = 577538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetNativeIP(this StackFrame stackFrame)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stackFrame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrameExtensions.NativeMethodInfoPtr_GetNativeIP_Public_Static_IntPtr_StackFrame_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x000454C0 File Offset: 0x000436C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577538, XrefRangeEnd = 577540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetNativeImageBase(this StackFrame stackFrame)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stackFrame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackFrameExtensions.NativeMethodInfoPtr_GetNativeImageBase_Public_Static_IntPtr_StackFrame_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00045518 File Offset: 0x00043718
		// Note: this type is marked as 'beforefieldinit'.
		static StackFrameExtensions()
		{
			Il2CppClassPointerStore<StackFrameExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "StackFrameExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackFrameExtensions>.NativeClassPtr);
			StackFrameExtensions.NativeMethodInfoPtr_HasNativeImage_Public_Static_Boolean_StackFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrameExtensions>.NativeClassPtr, 100664909);
			StackFrameExtensions.NativeMethodInfoPtr_HasMethod_Public_Static_Boolean_StackFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrameExtensions>.NativeClassPtr, 100664910);
			StackFrameExtensions.NativeMethodInfoPtr_HasILOffset_Public_Static_Boolean_StackFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrameExtensions>.NativeClassPtr, 100664911);
			StackFrameExtensions.NativeMethodInfoPtr_HasSource_Public_Static_Boolean_StackFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrameExtensions>.NativeClassPtr, 100664912);
			StackFrameExtensions.NativeMethodInfoPtr_GetNativeIP_Public_Static_IntPtr_StackFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrameExtensions>.NativeClassPtr, 100664913);
			StackFrameExtensions.NativeMethodInfoPtr_GetNativeImageBase_Public_Static_IntPtr_StackFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackFrameExtensions>.NativeClassPtr, 100664914);
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0000257C File Offset: 0x0000077C
		public StackFrameExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeMethodInfoPtr_HasNativeImage_Public_Static_Boolean_StackFrame_0;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeMethodInfoPtr_HasMethod_Public_Static_Boolean_StackFrame_0;

		// Token: 0x04000A80 RID: 2688
		private static readonly IntPtr NativeMethodInfoPtr_HasILOffset_Public_Static_Boolean_StackFrame_0;

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeMethodInfoPtr_HasSource_Public_Static_Boolean_StackFrame_0;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeIP_Public_Static_IntPtr_StackFrame_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeImageBase_Public_Static_IntPtr_StackFrame_0;
	}
}
