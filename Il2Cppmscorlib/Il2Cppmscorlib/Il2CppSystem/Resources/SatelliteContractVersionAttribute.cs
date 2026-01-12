using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Resources
{
	// Token: 0x020005CA RID: 1482
	public sealed class SatelliteContractVersionAttribute : Attribute
	{
		// Token: 0x0600452C RID: 17708 RVA: 0x00174718 File Offset: 0x00172918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339206, XrefRangeEnd = 1339215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SatelliteContractVersionAttribute(string version)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SatelliteContractVersionAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(version);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SatelliteContractVersionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600452D RID: 17709 RVA: 0x0017477C File Offset: 0x0017297C
		// Note: this type is marked as 'beforefieldinit'.
		static SatelliteContractVersionAttribute()
		{
			Il2CppClassPointerStore<SatelliteContractVersionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Resources", "SatelliteContractVersionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SatelliteContractVersionAttribute>.NativeClassPtr);
			SatelliteContractVersionAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SatelliteContractVersionAttribute>.NativeClassPtr, "<Version>k__BackingField");
			SatelliteContractVersionAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SatelliteContractVersionAttribute>.NativeClassPtr, 100672431);
		}

		// Token: 0x0600452E RID: 17710 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public SatelliteContractVersionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x001747D4 File Offset: 0x001729D4
		// (set) Token: 0x06004530 RID: 17712 RVA: 0x001747FD File Offset: 0x001729FD
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SatelliteContractVersionAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SatelliteContractVersionAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003988 RID: 14728
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003989 RID: 14729
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
