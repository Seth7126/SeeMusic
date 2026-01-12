using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Services.Core.Configuration.Internal;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000007 RID: 7
	public class DiagnosticsFactory : Object
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002E90 File Offset: 0x00001090
		public unsafe DiagnosticsHandler Handler
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsFactory.NativeMethodInfoPtr_get_Handler_Internal_get_DiagnosticsHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DiagnosticsHandler>(intPtr3) : null;
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002EE8 File Offset: 0x000010E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168444, XrefRangeEnd = 1168459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiagnosticsFactory(DiagnosticsHandler handler, IProjectConfiguration projectConfig)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(projectConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsFactory.NativeMethodInfoPtr__ctor_Public_Void_DiagnosticsHandler_IProjectConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002F64 File Offset: 0x00001164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168459, XrefRangeEnd = 1168467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDiagnostics Create(string packageName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsFactory.NativeMethodInfoPtr_Create_Public_Virtual_Final_New_IDiagnostics_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiagnostics>(intPtr3) : null;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002FD4 File Offset: 0x000011D4
		// Note: this type is marked as 'beforefieldinit'.
		static DiagnosticsFactory()
		{
			Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "DiagnosticsFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr);
			DiagnosticsFactory.NativeFieldInfoPtr_m_ProjectConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr, "m_ProjectConfig");
			DiagnosticsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr, "<CommonTags>k__BackingField");
			DiagnosticsFactory.NativeFieldInfoPtr_field_Private_DiagnosticsHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr, "<Handler>k__BackingField");
			DiagnosticsFactory.NativeMethodInfoPtr_get_Handler_Internal_get_DiagnosticsHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr, 100663319);
			DiagnosticsFactory.NativeMethodInfoPtr__ctor_Public_Void_DiagnosticsHandler_IProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr, 100663320);
			DiagnosticsFactory.NativeMethodInfoPtr_Create_Public_Virtual_Final_New_IDiagnostics_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsFactory>.NativeClassPtr, 100663321);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000022DB File Offset: 0x000004DB
		public DiagnosticsFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000032 RID: 50 RVA: 0x0000307C File Offset: 0x0000127C
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000030B0 File Offset: 0x000012B0
		public unsafe IProjectConfiguration m_ProjectConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsFactory.NativeFieldInfoPtr_m_ProjectConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IProjectConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsFactory.NativeFieldInfoPtr_m_ProjectConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000030D8 File Offset: 0x000012D8
		// (set) Token: 0x06000035 RID: 53 RVA: 0x0000310C File Offset: 0x0000130C
		public unsafe IReadOnlyDictionary<string, string> field_Private_IReadOnlyDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00003134 File Offset: 0x00001334
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003168 File Offset: 0x00001368
		public unsafe DiagnosticsHandler field_Private_DiagnosticsHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsFactory.NativeFieldInfoPtr_field_Private_DiagnosticsHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DiagnosticsHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsFactory.NativeFieldInfoPtr_field_Private_DiagnosticsHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_m_ProjectConfig;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DiagnosticsHandler_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_get_Handler_Internal_get_DiagnosticsHandler_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DiagnosticsHandler_IProjectConfiguration_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_Final_New_IDiagnostics_String_0;
	}
}
