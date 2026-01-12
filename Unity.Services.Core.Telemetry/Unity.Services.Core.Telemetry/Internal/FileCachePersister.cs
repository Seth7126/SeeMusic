using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000003 RID: 3
	public class FileCachePersister : global::Il2CppSystem.Object
	{
		// Token: 0x06000008 RID: 8 RVA: 0x000022E4 File Offset: 0x000004E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1168341, RefRangeEnd = 1168342, XrefRangeStart = 1168336, XrefRangeEnd = 1168341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAvailableFor(RuntimePlatform platform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileCachePersister.NativeMethodInfoPtr_IsAvailableFor_Internal_Static_Boolean_RuntimePlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002338 File Offset: 0x00000538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1168345, RefRangeEnd = 1168346, XrefRangeStart = 1168342, XrefRangeEnd = 1168345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPersistentDataPathFor(RuntimePlatform platform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileCachePersister.NativeMethodInfoPtr_GetPersistentDataPathFor_Internal_Static_String_RuntimePlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002388 File Offset: 0x00000588
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileCachePersister()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileCachePersister>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileCachePersister.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023D4 File Offset: 0x000005D4
		// Note: this type is marked as 'beforefieldinit'.
		static FileCachePersister()
		{
			Il2CppClassPointerStore<FileCachePersister>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "FileCachePersister");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileCachePersister>.NativeClassPtr);
			FileCachePersister.NativeMethodInfoPtr_IsAvailableFor_Internal_Static_Boolean_RuntimePlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister>.NativeClassPtr, 100663302);
			FileCachePersister.NativeMethodInfoPtr_GetPersistentDataPathFor_Internal_Static_String_RuntimePlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister>.NativeClassPtr, 100663303);
			FileCachePersister.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileCachePersister>.NativeClassPtr, 100663304);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022DB File Offset: 0x000004DB
		public FileCachePersister(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_IsAvailableFor_Internal_Static_Boolean_RuntimePlatform_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_GetPersistentDataPathFor_Internal_Static_String_RuntimePlatform_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
