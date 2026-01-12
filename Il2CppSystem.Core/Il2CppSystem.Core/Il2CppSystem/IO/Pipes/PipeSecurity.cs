using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Security.AccessControl;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x02000372 RID: 882
	public class PipeSecurity : NativeObjectSecurity
	{
		// Token: 0x06001D32 RID: 7474 RVA: 0x000A3A8C File Offset: 0x000A1C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876883, XrefRangeEnd = 876884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PipeSecurity()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PipeSecurity>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeSecurity.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x000A3AD8 File Offset: 0x000A1CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876884, XrefRangeEnd = 876885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PipeSecurity(SafePipeHandle safeHandle, AccessControlSections includeSections)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PipeSecurity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(safeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeSections;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeSecurity.NativeMethodInfoPtr__ctor_Internal_Void_SafePipeHandle_AccessControlSections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x000A3B50 File Offset: 0x000A1D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876885, XrefRangeEnd = 876893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAccessRule(PipeAccessRule rule)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rule);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeSecurity.NativeMethodInfoPtr_AddAccessRule_Public_Void_PipeAccessRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x000A3BAC File Offset: 0x000A1DAC
		// Note: this type is marked as 'beforefieldinit'.
		static PipeSecurity()
		{
			Il2CppClassPointerStore<PipeSecurity>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "PipeSecurity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PipeSecurity>.NativeClassPtr);
			PipeSecurity.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeSecurity>.NativeClassPtr, 100666916);
			PipeSecurity.NativeMethodInfoPtr__ctor_Internal_Void_SafePipeHandle_AccessControlSections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeSecurity>.NativeClassPtr, 100666917);
			PipeSecurity.NativeMethodInfoPtr_AddAccessRule_Public_Void_PipeAccessRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeSecurity>.NativeClassPtr, 100666918);
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x000A3C18 File Offset: 0x000A1E18
		public PipeSecurity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013D2 RID: 5074
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040013D3 RID: 5075
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SafePipeHandle_AccessControlSections_0;

		// Token: 0x040013D4 RID: 5076
		private static readonly IntPtr NativeMethodInfoPtr_AddAccessRule_Public_Void_PipeAccessRule_0;
	}
}
