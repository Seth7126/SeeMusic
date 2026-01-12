using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public sealed class Metric : ValueType
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00005D50 File Offset: 0x00003F50
		// Note: this type is marked as 'beforefieldinit'.
		static Metric()
		{
			Il2CppClassPointerStore<Metric>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "Metric");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Metric>.NativeClassPtr);
			Metric.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Metric>.NativeClassPtr, "Name");
			Metric.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Metric>.NativeClassPtr, "Value");
			Metric.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Metric>.NativeClassPtr, "Type");
			Metric.NativeFieldInfoPtr_Tags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Metric>.NativeClassPtr, "Tags");
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003C67 File Offset: 0x00001E67
		public Metric(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005DD0 File Offset: 0x00003FD0
		public Metric()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Metric>.NativeClassPtr))
		{
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005DE4 File Offset: 0x00003FE4
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00005E0D File Offset: 0x0000400D
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metric.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metric.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005E34 File Offset: 0x00004034
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00005E5C File Offset: 0x0000405C
		public unsafe double Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metric.NativeFieldInfoPtr_Value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metric.NativeFieldInfoPtr_Value)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005E80 File Offset: 0x00004080
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005EA8 File Offset: 0x000040A8
		public unsafe MetricType Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metric.NativeFieldInfoPtr_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metric.NativeFieldInfoPtr_Type)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005ECC File Offset: 0x000040CC
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00005F00 File Offset: 0x00004100
		public unsafe IDictionary<string, string> Tags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metric.NativeFieldInfoPtr_Tags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metric.NativeFieldInfoPtr_Tags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_Tags;
	}
}
