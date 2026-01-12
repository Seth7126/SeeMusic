using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppSystem.Diagnostics;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000D0 RID: 208
	public class ITraceWriter : Il2CppObjectBase
	{
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x000330E4 File Offset: 0x000312E4
		public unsafe virtual TraceLevel LevelFilter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITraceWriter.NativeMethodInfoPtr_get_LevelFilter_Public_Abstract_Virtual_New_get_TraceLevel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00033140 File Offset: 0x00031340
		[CallerCount(0)]
		public unsafe virtual void Trace(TraceLevel level, string message, Exception ex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITraceWriter.NativeMethodInfoPtr_Trace_Public_Abstract_Virtual_New_Void_TraceLevel_String_Exception_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000331D0 File Offset: 0x000313D0
		// Note: this type is marked as 'beforefieldinit'.
		static ITraceWriter()
		{
			Il2CppClassPointerStore<ITraceWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "ITraceWriter");
			ITraceWriter.NativeMethodInfoPtr_get_LevelFilter_Public_Abstract_Virtual_New_get_TraceLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITraceWriter>.NativeClassPtr, 100664461);
			ITraceWriter.NativeMethodInfoPtr_Trace_Public_Abstract_Virtual_New_Void_TraceLevel_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITraceWriter>.NativeClassPtr, 100664462);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00002D91 File Offset: 0x00000F91
		public ITraceWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeMethodInfoPtr_get_LevelFilter_Public_Abstract_Virtual_New_get_TraceLevel_0;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeMethodInfoPtr_Trace_Public_Abstract_Virtual_New_Void_TraceLevel_String_Exception_0;
	}
}
