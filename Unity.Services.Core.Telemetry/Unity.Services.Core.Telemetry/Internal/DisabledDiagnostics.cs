using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000008 RID: 8
	public class DisabledDiagnostics : Object
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00003190 File Offset: 0x00001390
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unity_Services_Core_Telemetry_Internal_IDiagnostics_SendDiagnostic(string name, string message, IDictionary<string, string> tags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledDiagnostics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IDiagnostics_SendDiagnostic_Private_Virtual_Final_New_Void_String_String_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000321C File Offset: 0x0000141C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisabledDiagnostics()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisabledDiagnostics>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledDiagnostics.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003268 File Offset: 0x00001468
		// Note: this type is marked as 'beforefieldinit'.
		static DisabledDiagnostics()
		{
			Il2CppClassPointerStore<DisabledDiagnostics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "DisabledDiagnostics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisabledDiagnostics>.NativeClassPtr);
			DisabledDiagnostics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IDiagnostics_SendDiagnostic_Private_Virtual_Final_New_Void_String_String_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledDiagnostics>.NativeClassPtr, 100663322);
			DisabledDiagnostics.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledDiagnostics>.NativeClassPtr, 100663323);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000022DB File Offset: 0x000004DB
		public DisabledDiagnostics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IDiagnostics_SendDiagnostic_Private_Virtual_Final_New_Void_String_String_IDictionary_2_String_String_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
