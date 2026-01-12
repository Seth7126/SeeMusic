using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000038 RID: 56
	public sealed class TelemetryDiagnosticParams : ValueType
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0000A544 File Offset: 0x00008744
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryDiagnosticParams(string diagnosticName, string diagnosticException)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(diagnosticName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(diagnosticException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnosticParams.NativeMethodInfoPtr__ctor_Internal_Void_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000A5C4 File Offset: 0x000087C4
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryDiagnosticParams()
		{
			Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryDiagnosticParams");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr);
			TelemetryDiagnosticParams.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr, "name");
			TelemetryDiagnosticParams.NativeFieldInfoPtr_exception = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr, "exception");
			TelemetryDiagnosticParams.NativeMethodInfoPtr__ctor_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr, 100663493);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000A630 File Offset: 0x00008830
		public TelemetryDiagnosticParams(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000A639 File Offset: 0x00008839
		public TelemetryDiagnosticParams()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr))
		{
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000A64C File Offset: 0x0000884C
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x0000A675 File Offset: 0x00008875
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticParams.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticParams.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000A69C File Offset: 0x0000889C
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x0000A6C5 File Offset: 0x000088C5
		public unsafe string exception
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticParams.NativeFieldInfoPtr_exception);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticParams.NativeFieldInfoPtr_exception), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeFieldInfoPtr_exception;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_0;
	}
}
