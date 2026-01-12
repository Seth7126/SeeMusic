using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200012B RID: 299
	public class MonitoringDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060011F6 RID: 4598 RVA: 0x0005CEF0 File Offset: 0x0005B0F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583794, XrefRangeEnd = 583798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonitoringDescriptionAttribute(string description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonitoringDescriptionAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(description);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonitoringDescriptionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x0005CF54 File Offset: 0x0005B154
		public unsafe override string Description
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583798, XrefRangeEnd = 583799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonitoringDescriptionAttribute.NativeMethodInfoPtr_get_Description_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x0005CFAC File Offset: 0x0005B1AC
		// Note: this type is marked as 'beforefieldinit'.
		static MonitoringDescriptionAttribute()
		{
			Il2CppClassPointerStore<MonitoringDescriptionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "MonitoringDescriptionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonitoringDescriptionAttribute>.NativeClassPtr);
			MonitoringDescriptionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonitoringDescriptionAttribute>.NativeClassPtr, 100665582);
			MonitoringDescriptionAttribute.NativeMethodInfoPtr_get_Description_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonitoringDescriptionAttribute>.NativeClassPtr, 100665583);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00031038 File Offset: 0x0002F238
		public MonitoringDescriptionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E07 RID: 3591
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000E08 RID: 3592
		private static readonly IntPtr NativeMethodInfoPtr_get_Description_Public_Virtual_get_String_0;
	}
}
