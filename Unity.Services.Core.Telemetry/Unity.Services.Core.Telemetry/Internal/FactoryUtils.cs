using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Services.Core.Configuration.Internal;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200002A RID: 42
	public static class FactoryUtils : Object
	{
		// Token: 0x0600013F RID: 319 RVA: 0x00007AE8 File Offset: 0x00005CE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1169137, RefRangeEnd = 1169139, XrefRangeStart = 1169113, XrefRangeEnd = 1169137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDictionary<string, string> CreatePackageTags(IProjectConfiguration projectConfig, string packageName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(projectConfig);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(packageName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FactoryUtils.NativeMethodInfoPtr_CreatePackageTags_Public_Static_IDictionary_2_String_String_IProjectConfiguration_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00007B5E File Offset: 0x00005D5E
		// Note: this type is marked as 'beforefieldinit'.
		static FactoryUtils()
		{
			Il2CppClassPointerStore<FactoryUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "FactoryUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FactoryUtils>.NativeClassPtr);
			FactoryUtils.NativeMethodInfoPtr_CreatePackageTags_Public_Static_IDictionary_2_String_String_IProjectConfiguration_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FactoryUtils>.NativeClassPtr, 100663411);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000022DB File Offset: 0x000004DB
		public FactoryUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_CreatePackageTags_Public_Static_IDictionary_2_String_String_IProjectConfiguration_String_0;
	}
}
