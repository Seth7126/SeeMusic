using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Net
{
	// Token: 0x020001DA RID: 474
	public class AutoWebProxyScriptEngine : Object
	{
		// Token: 0x06001B6D RID: 7021 RVA: 0x0008C690 File Offset: 0x0008A890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595827, XrefRangeEnd = 595828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetProxies(Uri destination, out IList<string> proxyList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AutoWebProxyScriptEngine.NativeMethodInfoPtr_GetProxies_Public_Boolean_Uri_byref_IList_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			proxyList = ((intPtr4 == 0) ? null : new IList(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x0008C728 File Offset: 0x0008A928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetProxies(Uri destination, out IList<string> proxyList, ref int syncStatus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &syncStatus;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AutoWebProxyScriptEngine.NativeMethodInfoPtr_GetProxies_Public_Boolean_Uri_byref_IList_1_String_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			proxyList = ((intPtr4 == 0) ? null : new IList(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x0008C7D4 File Offset: 0x0008A9D4
		// Note: this type is marked as 'beforefieldinit'.
		static AutoWebProxyScriptEngine()
		{
			Il2CppClassPointerStore<AutoWebProxyScriptEngine>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "AutoWebProxyScriptEngine");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AutoWebProxyScriptEngine>.NativeClassPtr);
			AutoWebProxyScriptEngine.NativeMethodInfoPtr_GetProxies_Public_Boolean_Uri_byref_IList_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoWebProxyScriptEngine>.NativeClassPtr, 100666802);
			AutoWebProxyScriptEngine.NativeMethodInfoPtr_GetProxies_Public_Boolean_Uri_byref_IList_1_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoWebProxyScriptEngine>.NativeClassPtr, 100666803);
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x0000257C File Offset: 0x0000077C
		public AutoWebProxyScriptEngine(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001688 RID: 5768
		private static readonly IntPtr NativeMethodInfoPtr_GetProxies_Public_Boolean_Uri_byref_IList_1_String_0;

		// Token: 0x04001689 RID: 5769
		private static readonly IntPtr NativeMethodInfoPtr_GetProxies_Public_Boolean_Uri_byref_IList_1_String_byref_Int32_0;
	}
}
