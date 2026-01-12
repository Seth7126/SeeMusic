using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000039 RID: 57
	public class TelemetryDiagnostics : Object
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x0000A6EC File Offset: 0x000088EC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryDiagnostics(ITelemetryDiagnosticsInstanceWrapper telemetryDiagnosticsInstanceWrapper)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryDiagnostics>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnosticsInstanceWrapper);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnostics.NativeMethodInfoPtr__ctor_Public_Void_ITelemetryDiagnosticsInstanceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000A750 File Offset: 0x00008950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159165, XrefRangeEnd = 1159180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SendDiagnostic(string diagnosticName, Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(diagnosticName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnostics.NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000A7C4 File Offset: 0x000089C4
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryDiagnostics()
		{
			Il2CppClassPointerStore<TelemetryDiagnostics>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryDiagnostics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryDiagnostics>.NativeClassPtr);
			TelemetryDiagnostics.NativeFieldInfoPtr_m_TelemetryDiagnosticsInstanceWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnostics>.NativeClassPtr, "m_TelemetryDiagnosticsInstanceWrapper");
			TelemetryDiagnostics.NativeMethodInfoPtr__ctor_Public_Void_ITelemetryDiagnosticsInstanceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnostics>.NativeClassPtr, 100663494);
			TelemetryDiagnostics.NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnostics>.NativeClassPtr, 100663495);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000027B0 File Offset: 0x000009B0
		public TelemetryDiagnostics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000A830 File Offset: 0x00008A30
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000A864 File Offset: 0x00008A64
		public unsafe ITelemetryDiagnosticsInstanceWrapper m_TelemetryDiagnosticsInstanceWrapper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnostics.NativeFieldInfoPtr_m_TelemetryDiagnosticsInstanceWrapper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnosticsInstanceWrapper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnostics.NativeFieldInfoPtr_m_TelemetryDiagnosticsInstanceWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnosticsInstanceWrapper;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ITelemetryDiagnosticsInstanceWrapper_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_Exception_0;
	}
}
