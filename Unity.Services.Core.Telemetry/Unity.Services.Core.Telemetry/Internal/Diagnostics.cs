using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000006 RID: 6
	public class Diagnostics : Object
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002B78 File Offset: 0x00000D78
		public unsafe DiagnosticsHandler Handler
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Diagnostics.NativeMethodInfoPtr_get_Handler_Internal_get_DiagnosticsHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DiagnosticsHandler>(intPtr3) : null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002BD0 File Offset: 0x00000DD0
		public unsafe IDictionary<string, string> PackageTags
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Diagnostics.NativeMethodInfoPtr_get_PackageTags_Internal_get_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002C28 File Offset: 0x00000E28
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Diagnostics(DiagnosticsHandler handler, IDictionary<string, string> packageTags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Diagnostics>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(packageTags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Diagnostics.NativeMethodInfoPtr__ctor_Public_Void_DiagnosticsHandler_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002CA4 File Offset: 0x00000EA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168413, XrefRangeEnd = 1168444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SendDiagnostic(string name, string message, IDictionary<string, string> tags = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Diagnostics.NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_String_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002D30 File Offset: 0x00000F30
		// Note: this type is marked as 'beforefieldinit'.
		static Diagnostics()
		{
			Il2CppClassPointerStore<Diagnostics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "Diagnostics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Diagnostics>.NativeClassPtr);
			Diagnostics.NativeFieldInfoPtr_field_Private_DiagnosticsHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Diagnostics>.NativeClassPtr, "<Handler>k__BackingField");
			Diagnostics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Diagnostics>.NativeClassPtr, "<PackageTags>k__BackingField");
			Diagnostics.NativeMethodInfoPtr_get_Handler_Internal_get_DiagnosticsHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Diagnostics>.NativeClassPtr, 100663315);
			Diagnostics.NativeMethodInfoPtr_get_PackageTags_Internal_get_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Diagnostics>.NativeClassPtr, 100663316);
			Diagnostics.NativeMethodInfoPtr__ctor_Public_Void_DiagnosticsHandler_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Diagnostics>.NativeClassPtr, 100663317);
			Diagnostics.NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_String_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Diagnostics>.NativeClassPtr, 100663318);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000022DB File Offset: 0x000004DB
		public Diagnostics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002DD8 File Offset: 0x00000FD8
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002E0C File Offset: 0x0000100C
		public unsafe DiagnosticsHandler field_Private_DiagnosticsHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Diagnostics.NativeFieldInfoPtr_field_Private_DiagnosticsHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DiagnosticsHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Diagnostics.NativeFieldInfoPtr_field_Private_DiagnosticsHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002E34 File Offset: 0x00001034
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002E68 File Offset: 0x00001068
		public unsafe IDictionary<string, string> field_Private_IDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Diagnostics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Diagnostics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DiagnosticsHandler_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_get_Handler_Internal_get_DiagnosticsHandler_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_get_PackageTags_Internal_get_IDictionary_2_String_String_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DiagnosticsHandler_IDictionary_2_String_String_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_String_IDictionary_2_String_String_0;
	}
}
