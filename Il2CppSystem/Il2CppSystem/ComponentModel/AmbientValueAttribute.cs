using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x02000293 RID: 659
	public sealed class AmbientValueAttribute : Attribute
	{
		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x0600271C RID: 10012 RVA: 0x000C2864 File Offset: 0x000C0A64
		public unsafe Object Value
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmbientValueAttribute.NativeMethodInfoPtr_get_Value_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x000C28BC File Offset: 0x000C0ABC
		// Note: this type is marked as 'beforefieldinit'.
		static AmbientValueAttribute()
		{
			Il2CppClassPointerStore<AmbientValueAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "AmbientValueAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmbientValueAttribute>.NativeClassPtr);
			AmbientValueAttribute.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmbientValueAttribute>.NativeClassPtr, "<Value>k__BackingField");
			AmbientValueAttribute.NativeMethodInfoPtr_get_Value_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmbientValueAttribute>.NativeClassPtr, 100667928);
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x00003353 File Offset: 0x00001553
		public AmbientValueAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x0600271F RID: 10015 RVA: 0x000C2914 File Offset: 0x000C0B14
		// (set) Token: 0x06002720 RID: 10016 RVA: 0x000C2948 File Offset: 0x000C0B48
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbientValueAttribute.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmbientValueAttribute.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F15 RID: 7957
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04001F16 RID: 7958
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Object_0;
	}
}
