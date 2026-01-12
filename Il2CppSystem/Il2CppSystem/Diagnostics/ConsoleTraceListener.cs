using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200038B RID: 907
	public class ConsoleTraceListener : TextWriterTraceListener
	{
		// Token: 0x06003321 RID: 13089 RVA: 0x001039AC File Offset: 0x00101BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619913, XrefRangeEnd = 619916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConsoleTraceListener()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConsoleTraceListener>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleTraceListener.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x001039F8 File Offset: 0x00101BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619916, XrefRangeEnd = 619919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConsoleTraceListener(bool useErrorStream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConsoleTraceListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref useErrorStream;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x00103A58 File Offset: 0x00101C58
		// Note: this type is marked as 'beforefieldinit'.
		static ConsoleTraceListener()
		{
			Il2CppClassPointerStore<ConsoleTraceListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ConsoleTraceListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConsoleTraceListener>.NativeClassPtr);
			ConsoleTraceListener.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleTraceListener>.NativeClassPtr, 100669595);
			ConsoleTraceListener.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleTraceListener>.NativeClassPtr, 100669596);
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x00047694 File Offset: 0x00045894
		public ConsoleTraceListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400279E RID: 10142
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400279F RID: 10143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
	}
}
