using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000006 RID: 6
	public class IMetrics : Il2CppObjectBase
	{
		// Token: 0x0600000D RID: 13 RVA: 0x000022F8 File Offset: 0x000004F8
		[CallerCount(0)]
		public unsafe virtual void SendGaugeMetric(string name, double value = 0.0, IDictionary<string, string> tags = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMetrics.NativeMethodInfoPtr_SendGaugeMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002388 File Offset: 0x00000588
		[CallerCount(0)]
		public unsafe virtual void SendHistogramMetric(string name, double time, IDictionary<string, string> tags = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMetrics.NativeMethodInfoPtr_SendHistogramMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002418 File Offset: 0x00000618
		[CallerCount(0)]
		public unsafe virtual void SendSumMetric(string name, double value = 1.0, IDictionary<string, string> tags = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMetrics.NativeMethodInfoPtr_SendSumMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000024A8 File Offset: 0x000006A8
		// Note: this type is marked as 'beforefieldinit'.
		static IMetrics()
		{
			Il2CppClassPointerStore<IMetrics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Telemetry.Internal", "IMetrics");
			IMetrics.NativeMethodInfoPtr_SendGaugeMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMetrics>.NativeClassPtr, 100663301);
			IMetrics.NativeMethodInfoPtr_SendHistogramMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMetrics>.NativeClassPtr, 100663302);
			IMetrics.NativeMethodInfoPtr_SendSumMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMetrics>.NativeClassPtr, 100663303);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000206B File Offset: 0x0000026B
		public IMetrics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_SendGaugeMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_SendHistogramMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_SendSumMetric_Public_Abstract_Virtual_New_Void_String_Double_IDictionary_2_String_String_0;
	}
}
