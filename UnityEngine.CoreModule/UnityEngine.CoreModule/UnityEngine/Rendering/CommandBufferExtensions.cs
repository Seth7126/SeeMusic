using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008AB RID: 2219
	public static class CommandBufferExtensions : Object
	{
		// Token: 0x06002D64 RID: 11620 RVA: 0x00090A5C File Offset: 0x0008EC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842954, XrefRangeEnd = 842956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SwitchIntoFastMemory(CommandBuffer cmd, ref RenderTargetIdentifier rt, FastMemoryFlags fastMemoryFlags, float residency, bool copyContents)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rt;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fastMemoryFlags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref residency;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyContents;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferExtensions.NativeMethodInfoPtr_Internal_SwitchIntoFastMemory_Private_Static_Void_CommandBuffer_byref_RenderTargetIdentifier_FastMemoryFlags_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x00090AF4 File Offset: 0x0008ECF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842956, XrefRangeEnd = 842958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SwitchOutOfFastMemory(CommandBuffer cmd, ref RenderTargetIdentifier rt, bool copyContents)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rt;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyContents;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferExtensions.NativeMethodInfoPtr_Internal_SwitchOutOfFastMemory_Private_Static_Void_CommandBuffer_byref_RenderTargetIdentifier_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x00090B68 File Offset: 0x0008ED68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 842960, RefRangeEnd = 842962, XrefRangeStart = 842958, XrefRangeEnd = 842960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SwitchIntoFastMemory(this CommandBuffer cmd, RenderTargetIdentifier rid, FastMemoryFlags fastMemoryFlags, float residency, bool copyContents)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rid;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fastMemoryFlags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref residency;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyContents;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferExtensions.NativeMethodInfoPtr_SwitchIntoFastMemory_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_FastMemoryFlags_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x00090C00 File Offset: 0x0008EE00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842964, RefRangeEnd = 842965, XrefRangeStart = 842962, XrefRangeEnd = 842964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SwitchOutOfFastMemory(this CommandBuffer cmd, RenderTargetIdentifier rid, bool copyContents)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rid;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyContents;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferExtensions.NativeMethodInfoPtr_SwitchOutOfFastMemory_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x00090C70 File Offset: 0x0008EE70
		// Note: this type is marked as 'beforefieldinit'.
		static CommandBufferExtensions()
		{
			Il2CppClassPointerStore<CommandBufferExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "CommandBufferExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommandBufferExtensions>.NativeClassPtr);
			CommandBufferExtensions.NativeMethodInfoPtr_Internal_SwitchIntoFastMemory_Private_Static_Void_CommandBuffer_byref_RenderTargetIdentifier_FastMemoryFlags_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferExtensions>.NativeClassPtr, 100666581);
			CommandBufferExtensions.NativeMethodInfoPtr_Internal_SwitchOutOfFastMemory_Private_Static_Void_CommandBuffer_byref_RenderTargetIdentifier_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferExtensions>.NativeClassPtr, 100666582);
			CommandBufferExtensions.NativeMethodInfoPtr_SwitchIntoFastMemory_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_FastMemoryFlags_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferExtensions>.NativeClassPtr, 100666583);
			CommandBufferExtensions.NativeMethodInfoPtr_SwitchOutOfFastMemory_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferExtensions>.NativeClassPtr, 100666584);
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x000039F2 File Offset: 0x00001BF2
		public CommandBufferExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B73 RID: 7027
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SwitchIntoFastMemory_Private_Static_Void_CommandBuffer_byref_RenderTargetIdentifier_FastMemoryFlags_Single_Boolean_0;

		// Token: 0x04001B74 RID: 7028
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SwitchOutOfFastMemory_Private_Static_Void_CommandBuffer_byref_RenderTargetIdentifier_Boolean_0;

		// Token: 0x04001B75 RID: 7029
		private static readonly IntPtr NativeMethodInfoPtr_SwitchIntoFastMemory_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_FastMemoryFlags_Single_Boolean_0;

		// Token: 0x04001B76 RID: 7030
		private static readonly IntPtr NativeMethodInfoPtr_SwitchOutOfFastMemory_Public_Static_Void_CommandBuffer_RenderTargetIdentifier_Boolean_0;
	}
}
