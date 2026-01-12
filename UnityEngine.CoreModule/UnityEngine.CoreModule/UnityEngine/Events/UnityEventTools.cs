using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Events
{
	// Token: 0x02000722 RID: 1826
	public class UnityEventTools : Object
	{
		// Token: 0x06002613 RID: 9747 RVA: 0x00078160 File Offset: 0x00076360
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 837219, RefRangeEnd = 837224, XrefRangeStart = 837188, XrefRangeEnd = 837219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TidyAssemblyTypeName(string assemblyTypeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyTypeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityEventTools.NativeMethodInfoPtr_TidyAssemblyTypeName_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x000781B3 File Offset: 0x000763B3
		// Note: this type is marked as 'beforefieldinit'.
		static UnityEventTools()
		{
			Il2CppClassPointerStore<UnityEventTools>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Events", "UnityEventTools");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityEventTools>.NativeClassPtr);
			UnityEventTools.NativeMethodInfoPtr_TidyAssemblyTypeName_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityEventTools>.NativeClassPtr, 100666097);
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000039F2 File Offset: 0x00001BF2
		public UnityEventTools(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400171A RID: 5914
		private static readonly IntPtr NativeMethodInfoPtr_TidyAssemblyTypeName_Internal_Static_String_String_0;
	}
}
