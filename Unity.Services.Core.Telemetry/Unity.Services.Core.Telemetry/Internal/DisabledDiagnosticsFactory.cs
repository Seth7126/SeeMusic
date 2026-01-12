using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000009 RID: 9
	public class DisabledDiagnosticsFactory : Object
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000032C0 File Offset: 0x000014C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168467, XrefRangeEnd = 1168471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDiagnostics Unity_Services_Core_Telemetry_Internal_IDiagnosticsFactory_Create(string packageName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledDiagnosticsFactory.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IDiagnosticsFactory_Create_Private_Virtual_Final_New_IDiagnostics_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiagnostics>(intPtr3) : null;
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003330 File Offset: 0x00001530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168471, XrefRangeEnd = 1168480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisabledDiagnosticsFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisabledDiagnosticsFactory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledDiagnosticsFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000337C File Offset: 0x0000157C
		// Note: this type is marked as 'beforefieldinit'.
		static DisabledDiagnosticsFactory()
		{
			Il2CppClassPointerStore<DisabledDiagnosticsFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "DisabledDiagnosticsFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisabledDiagnosticsFactory>.NativeClassPtr);
			DisabledDiagnosticsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisabledDiagnosticsFactory>.NativeClassPtr, "<Unity.Services.Core.Telemetry.Internal.IDiagnosticsFactory.CommonTags>k__BackingField");
			DisabledDiagnosticsFactory.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IDiagnosticsFactory_Create_Private_Virtual_Final_New_IDiagnostics_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledDiagnosticsFactory>.NativeClassPtr, 100663324);
			DisabledDiagnosticsFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledDiagnosticsFactory>.NativeClassPtr, 100663325);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000022DB File Offset: 0x000004DB
		public DisabledDiagnosticsFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000033E8 File Offset: 0x000015E8
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000341C File Offset: 0x0000161C
		public unsafe IReadOnlyDictionary<string, string> field_Private_IReadOnlyDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisabledDiagnosticsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisabledDiagnosticsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IDiagnosticsFactory_Create_Private_Virtual_Final_New_IDiagnostics_String_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
