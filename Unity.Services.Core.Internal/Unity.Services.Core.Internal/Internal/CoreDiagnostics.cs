using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using Unity.Services.Core.Telemetry.Internal;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000043 RID: 67
	public class CoreDiagnostics : Object
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00007750 File Offset: 0x00005950
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00007798 File Offset: 0x00005998
		public unsafe static CoreDiagnostics Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160523, XrefRangeEnd = 1160525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreDiagnostics_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CoreDiagnostics>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160525, XrefRangeEnd = 1160529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreDiagnostics_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000077E4 File Offset: 0x000059E4
		public unsafe IDictionary<string, string> CoreTags
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_get_CoreTags_Public_get_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000783C File Offset: 0x00005A3C
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00007894 File Offset: 0x00005A94
		public unsafe IDiagnosticsComponentProvider DiagnosticsComponentProvider
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_get_DiagnosticsComponentProvider_Internal_get_IDiagnosticsComponentProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiagnosticsComponentProvider>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_set_DiagnosticsComponentProvider_Internal_set_Void_IDiagnosticsComponentProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000078F0 File Offset: 0x00005AF0
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00007948 File Offset: 0x00005B48
		public unsafe IDiagnostics Diagnostics
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_get_Diagnostics_Internal_get_IDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiagnostics>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_set_Diagnostics_Internal_set_Void_IDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000079A4 File Offset: 0x00005BA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160536, RefRangeEnd = 1160537, XrefRangeStart = 1160529, XrefRangeEnd = 1160536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProjectConfiguration(string serializedProjectConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(serializedProjectConfig);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_SetProjectConfiguration_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007A00 File Offset: 0x00005C00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160537, XrefRangeEnd = 1160548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendCircularDependencyDiagnostics(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_SendCircularDependencyDiagnostics_Public_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00007A5C File Offset: 0x00005C5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160559, RefRangeEnd = 1160560, XrefRangeStart = 1160548, XrefRangeEnd = 1160559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendCorePackageInitDiagnostics(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_SendCorePackageInitDiagnostics_Public_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007AB8 File Offset: 0x00005CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160560, XrefRangeEnd = 1160571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendOperateServicesInitDiagnostics(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_SendOperateServicesInitDiagnostics_Public_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007B14 File Offset: 0x00005D14
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1160583, RefRangeEnd = 1160593, XrefRangeStart = 1160571, XrefRangeEnd = 1160583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SendCoreDiagnosticsAsync(string diagnosticName, Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(diagnosticName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exception);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_SendCoreDiagnosticsAsync_Internal_Task_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007B9C File Offset: 0x00005D9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160593, XrefRangeEnd = 1160606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnSendFailed(Task failedSendTask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(failedSendTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_OnSendFailed_Private_Static_Void_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00007BE8 File Offset: 0x00005DE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160606, XrefRangeEnd = 1160620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<IDiagnostics> GetOrCreateDiagnosticsAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr_GetOrCreateDiagnosticsAsync_Internal_Task_1_IDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IDiagnostics>>(intPtr3) : null;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007C40 File Offset: 0x00005E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160620, XrefRangeEnd = 1160629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreDiagnostics()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007C8C File Offset: 0x00005E8C
		// Note: this type is marked as 'beforefieldinit'.
		static CoreDiagnostics()
		{
			Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "CoreDiagnostics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr);
			CoreDiagnostics.NativeFieldInfoPtr_field_Private_Static_CoreDiagnostics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, "<Instance>k__BackingField");
			CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, "<CoreTags>k__BackingField");
			CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDiagnosticsComponentProvider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, "<DiagnosticsComponentProvider>k__BackingField");
			CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDiagnostics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, "<Diagnostics>k__BackingField");
			CoreDiagnostics.NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663412);
			CoreDiagnostics.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663413);
			CoreDiagnostics.NativeMethodInfoPtr_get_CoreTags_Public_get_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663414);
			CoreDiagnostics.NativeMethodInfoPtr_get_DiagnosticsComponentProvider_Internal_get_IDiagnosticsComponentProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663415);
			CoreDiagnostics.NativeMethodInfoPtr_set_DiagnosticsComponentProvider_Internal_set_Void_IDiagnosticsComponentProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663416);
			CoreDiagnostics.NativeMethodInfoPtr_get_Diagnostics_Internal_get_IDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663417);
			CoreDiagnostics.NativeMethodInfoPtr_set_Diagnostics_Internal_set_Void_IDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663418);
			CoreDiagnostics.NativeMethodInfoPtr_SetProjectConfiguration_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663419);
			CoreDiagnostics.NativeMethodInfoPtr_SendCircularDependencyDiagnostics_Public_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663420);
			CoreDiagnostics.NativeMethodInfoPtr_SendCorePackageInitDiagnostics_Public_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663421);
			CoreDiagnostics.NativeMethodInfoPtr_SendOperateServicesInitDiagnostics_Public_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663422);
			CoreDiagnostics.NativeMethodInfoPtr_SendCoreDiagnosticsAsync_Internal_Task_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663423);
			CoreDiagnostics.NativeMethodInfoPtr_OnSendFailed_Private_Static_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663424);
			CoreDiagnostics.NativeMethodInfoPtr_GetOrCreateDiagnosticsAsync_Internal_Task_1_IDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663425);
			CoreDiagnostics.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, 100663426);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00002E68 File Offset: 0x00001068
		public CoreDiagnostics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00007E38 File Offset: 0x00006038
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00007E63 File Offset: 0x00006063
		public unsafe static CoreDiagnostics field_Private_Static_CoreDiagnostics_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreDiagnostics.NativeFieldInfoPtr_field_Private_Static_CoreDiagnostics_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreDiagnostics>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreDiagnostics.NativeFieldInfoPtr_field_Private_Static_CoreDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00007E78 File Offset: 0x00006078
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00007EAC File Offset: 0x000060AC
		public unsafe IDictionary<string, string> field_Private_IDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00007ED4 File Offset: 0x000060D4
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00007F08 File Offset: 0x00006108
		public unsafe IDiagnosticsComponentProvider field_Private_IDiagnosticsComponentProvider_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDiagnosticsComponentProvider_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDiagnosticsComponentProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDiagnosticsComponentProvider_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00007F30 File Offset: 0x00006130
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00007F64 File Offset: 0x00006164
		public unsafe IDiagnostics field_Private_IDiagnostics_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDiagnostics_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics.NativeFieldInfoPtr_field_Private_IDiagnostics_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_CoreDiagnostics_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDiagnosticsComponentProvider_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDiagnostics_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreDiagnostics_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreDiagnostics_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_get_CoreTags_Public_get_IDictionary_2_String_String_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_get_DiagnosticsComponentProvider_Internal_get_IDiagnosticsComponentProvider_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_set_DiagnosticsComponentProvider_Internal_set_Void_IDiagnosticsComponentProvider_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_get_Diagnostics_Internal_get_IDiagnostics_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_set_Diagnostics_Internal_set_Void_IDiagnostics_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_SetProjectConfiguration_Public_Void_String_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_SendCircularDependencyDiagnostics_Public_Void_Exception_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_SendCorePackageInitDiagnostics_Public_Void_Exception_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_SendOperateServicesInitDiagnostics_Public_Void_Exception_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_SendCoreDiagnosticsAsync_Internal_Task_String_Exception_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_OnSendFailed_Private_Static_Void_Task_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateDiagnosticsAsync_Internal_Task_1_IDiagnostics_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000044 RID: 68
		[ObfuscatedName("Unity.Services.Core.Internal.CoreDiagnostics/<SendCoreDiagnosticsAsync>d__24")]
		public sealed class _SendCoreDiagnosticsAsync_d__24 : ValueType
		{
			// Token: 0x06000149 RID: 329 RVA: 0x00007F8C File Offset: 0x0000618C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160419, XrefRangeEnd = 1160452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600014A RID: 330 RVA: 0x00007FD4 File Offset: 0x000061D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160452, XrefRangeEnd = 1160456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600014B RID: 331 RVA: 0x00008034 File Offset: 0x00006234
			// Note: this type is marked as 'beforefieldinit'.
			static _SendCoreDiagnosticsAsync_d__24()
			{
				Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, "<SendCoreDiagnosticsAsync>d__24");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr);
				CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr, "<>1__state");
				CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr, "<>t__builder");
				CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_field_Public_CoreDiagnostics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr, "<>4__this");
				CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_diagnosticName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr, "diagnosticName");
				CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_exception = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr, "exception");
				CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr, "<>u__1");
				CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr, 100663427);
				CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr, 100663428);
			}

			// Token: 0x0600014C RID: 332 RVA: 0x00003B54 File Offset: 0x00001D54
			public _SendCoreDiagnosticsAsync_d__24(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600014D RID: 333 RVA: 0x000080FF File Offset: 0x000062FF
			public _SendCoreDiagnosticsAsync_d__24()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreDiagnostics._SendCoreDiagnosticsAsync_d__24>.NativeClassPtr))
			{
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x0600014E RID: 334 RVA: 0x00008114 File Offset: 0x00006314
			// (set) Token: 0x0600014F RID: 335 RVA: 0x0000813C File Offset: 0x0000633C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x06000150 RID: 336 RVA: 0x00008160 File Offset: 0x00006360
			// (set) Token: 0x06000151 RID: 337 RVA: 0x00008192 File Offset: 0x00006392
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x06000152 RID: 338 RVA: 0x000081C8 File Offset: 0x000063C8
			// (set) Token: 0x06000153 RID: 339 RVA: 0x000081FC File Offset: 0x000063FC
			public unsafe CoreDiagnostics field_Public_CoreDiagnostics_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_field_Public_CoreDiagnostics_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreDiagnostics>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_field_Public_CoreDiagnostics_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x06000154 RID: 340 RVA: 0x00008224 File Offset: 0x00006424
			// (set) Token: 0x06000155 RID: 341 RVA: 0x0000824D File Offset: 0x0000644D
			public unsafe string diagnosticName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_diagnosticName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_diagnosticName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x06000156 RID: 342 RVA: 0x00008274 File Offset: 0x00006474
			// (set) Token: 0x06000157 RID: 343 RVA: 0x000082A8 File Offset: 0x000064A8
			public unsafe Exception exception
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_exception);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr_exception), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x06000158 RID: 344 RVA: 0x000082D0 File Offset: 0x000064D0
			// (set) Token: 0x06000159 RID: 345 RVA: 0x00008304 File Offset: 0x00006504
			public unsafe TaskAwaiter<IDiagnostics> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<IDiagnostics>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._SendCoreDiagnosticsAsync_d__24.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CoreDiagnostics_0;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeFieldInfoPtr_diagnosticName;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeFieldInfoPtr_exception;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000045 RID: 69
		[ObfuscatedName("Unity.Services.Core.Internal.CoreDiagnostics/<GetOrCreateDiagnosticsAsync>d__26")]
		public sealed class _GetOrCreateDiagnosticsAsync_d__26 : ValueType
		{
			// Token: 0x0600015A RID: 346 RVA: 0x0000832C File Offset: 0x0000652C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160456, XrefRangeEnd = 1160517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600015B RID: 347 RVA: 0x00008374 File Offset: 0x00006574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160517, XrefRangeEnd = 1160523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600015C RID: 348 RVA: 0x000083D4 File Offset: 0x000065D4
			// Note: this type is marked as 'beforefieldinit'.
			static _GetOrCreateDiagnosticsAsync_d__26()
			{
				Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreDiagnostics>.NativeClassPtr, "<GetOrCreateDiagnosticsAsync>d__26");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr);
				CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr, "<>1__state");
				CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr, "<>t__builder");
				CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr_field_Public_CoreDiagnostics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr, "<>4__this");
				CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr, "<>u__1");
				CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr, "<>u__2");
				CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr, 100663429);
				CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr, 100663430);
			}

			// Token: 0x0600015D RID: 349 RVA: 0x00003B54 File Offset: 0x00001D54
			public _GetOrCreateDiagnosticsAsync_d__26(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600015E RID: 350 RVA: 0x0000848B File Offset: 0x0000668B
			public _GetOrCreateDiagnosticsAsync_d__26()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26>.NativeClassPtr))
			{
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x0600015F RID: 351 RVA: 0x000084A0 File Offset: 0x000066A0
			// (set) Token: 0x06000160 RID: 352 RVA: 0x000084C8 File Offset: 0x000066C8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000161 RID: 353 RVA: 0x000084EC File Offset: 0x000066EC
			// (set) Token: 0x06000162 RID: 354 RVA: 0x00008520 File Offset: 0x00006720
			public unsafe AsyncTaskMethodBuilder<IDiagnostics> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<IDiagnostics>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000163 RID: 355 RVA: 0x00008548 File Offset: 0x00006748
			// (set) Token: 0x06000164 RID: 356 RVA: 0x0000857C File Offset: 0x0000677C
			public unsafe CoreDiagnostics field_Public_CoreDiagnostics_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr_field_Public_CoreDiagnostics_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreDiagnostics>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr_field_Public_CoreDiagnostics_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x06000165 RID: 357 RVA: 0x000085A4 File Offset: 0x000067A4
			// (set) Token: 0x06000166 RID: 358 RVA: 0x000085D8 File Offset: 0x000067D8
			public unsafe TaskAwaiter<IDiagnosticsFactory> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<IDiagnosticsFactory>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x06000167 RID: 359 RVA: 0x00008600 File Offset: 0x00006800
			// (set) Token: 0x06000168 RID: 360 RVA: 0x00008634 File Offset: 0x00006834
			public unsafe TaskAwaiter<string> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreDiagnostics._GetOrCreateDiagnosticsAsync_d__26.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CoreDiagnostics_0;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
