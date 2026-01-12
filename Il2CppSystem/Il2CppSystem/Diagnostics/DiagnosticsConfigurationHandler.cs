using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200038E RID: 910
	public class DiagnosticsConfigurationHandler : Object
	{
		// Token: 0x0600333C RID: 13116 RVA: 0x001042FC File Offset: 0x001024FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619970, XrefRangeEnd = 619973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiagnosticsConfigurationHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiagnosticsConfigurationHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsConfigurationHandler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x00104348 File Offset: 0x00102548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619973, XrefRangeEnd = 619976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Create(Object parent, Object configContext, XmlNode section)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(configContext);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(section);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DiagnosticsConfigurationHandler.NativeMethodInfoPtr_Create_Public_Virtual_New_Object_Object_Object_XmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x001043F0 File Offset: 0x001025F0
		// Note: this type is marked as 'beforefieldinit'.
		static DiagnosticsConfigurationHandler()
		{
			Il2CppClassPointerStore<DiagnosticsConfigurationHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "DiagnosticsConfigurationHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiagnosticsConfigurationHandler>.NativeClassPtr);
			DiagnosticsConfigurationHandler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsConfigurationHandler>.NativeClassPtr, 100669614);
			DiagnosticsConfigurationHandler.NativeMethodInfoPtr_Create_Public_Virtual_New_Object_Object_Object_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsConfigurationHandler>.NativeClassPtr, 100669615);
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x0000257C File Offset: 0x0000077C
		public DiagnosticsConfigurationHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027B2 RID: 10162
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040027B3 RID: 10163
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_New_Object_Object_Object_XmlNode_0;
	}
}
