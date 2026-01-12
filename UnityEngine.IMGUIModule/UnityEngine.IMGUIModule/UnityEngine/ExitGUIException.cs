using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200006D RID: 109
	public sealed class ExitGUIException : Exception
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x00018C70 File Offset: 0x00016E70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089465, RefRangeEnd = 1089466, XrefRangeStart = 1089459, XrefRangeEnd = 1089465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExitGUIException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExitGUIException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExitGUIException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00018CBC File Offset: 0x00016EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089466, XrefRangeEnd = 1089472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExitGUIException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExitGUIException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExitGUIException.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00018D20 File Offset: 0x00016F20
		// Note: this type is marked as 'beforefieldinit'.
		static ExitGUIException()
		{
			Il2CppClassPointerStore<ExitGUIException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "ExitGUIException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExitGUIException>.NativeClassPtr);
			ExitGUIException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExitGUIException>.NativeClassPtr, 100663838);
			ExitGUIException.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExitGUIException>.NativeClassPtr, 100663839);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00018D78 File Offset: 0x00016F78
		public ExitGUIException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;
	}
}
