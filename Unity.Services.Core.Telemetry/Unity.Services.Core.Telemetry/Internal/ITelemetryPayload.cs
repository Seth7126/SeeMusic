using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000018 RID: 24
	public class ITelemetryPayload : Il2CppObjectBase
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005BC8 File Offset: 0x00003DC8
		public unsafe virtual Dictionary<string, string> CommonTags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryPayload.NativeMethodInfoPtr_get_CommonTags_Public_Abstract_Virtual_New_get_Dictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00005C2C File Offset: 0x00003E2C
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryPayload.NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005C88 File Offset: 0x00003E88
		[CallerCount(0)]
		public unsafe virtual void Add(ITelemetryEvent telemetryEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(telemetryEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryPayload.NativeMethodInfoPtr_Add_Public_Abstract_Virtual_New_Void_ITelemetryEvent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005CEC File Offset: 0x00003EEC
		// Note: this type is marked as 'beforefieldinit'.
		static ITelemetryPayload()
		{
			Il2CppClassPointerStore<ITelemetryPayload>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "ITelemetryPayload");
			ITelemetryPayload.NativeMethodInfoPtr_get_CommonTags_Public_Abstract_Virtual_New_get_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryPayload>.NativeClassPtr, 100663378);
			ITelemetryPayload.NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryPayload>.NativeClassPtr, 100663379);
			ITelemetryPayload.NativeMethodInfoPtr_Add_Public_Abstract_Virtual_New_Void_ITelemetryEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryPayload>.NativeClassPtr, 100663380);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002B6D File Offset: 0x00000D6D
		public ITelemetryPayload(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_get_CommonTags_Public_Abstract_Virtual_New_get_Dictionary_2_String_String_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Abstract_Virtual_New_Void_ITelemetryEvent_0;
	}
}
