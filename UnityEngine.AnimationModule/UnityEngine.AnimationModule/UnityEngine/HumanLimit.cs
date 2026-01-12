using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000D6 RID: 214
	[StructLayout(2)]
	public struct HumanLimit
	{
		// Token: 0x06000389 RID: 905 RVA: 0x00007760 File Offset: 0x00005960
		// Note: this type is marked as 'beforefieldinit'.
		static HumanLimit()
		{
			Il2CppClassPointerStore<HumanLimit>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "HumanLimit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HumanLimit>.NativeClassPtr);
			HumanLimit.NativeFieldInfoPtr_m_Min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanLimit>.NativeClassPtr, "m_Min");
			HumanLimit.NativeFieldInfoPtr_m_Max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanLimit>.NativeClassPtr, "m_Max");
			HumanLimit.NativeFieldInfoPtr_m_Center = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanLimit>.NativeClassPtr, "m_Center");
			HumanLimit.NativeFieldInfoPtr_m_AxisLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanLimit>.NativeClassPtr, "m_AxisLength");
			HumanLimit.NativeFieldInfoPtr_m_UseDefaultValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HumanLimit>.NativeClassPtr, "m_UseDefaultValues");
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000077F4 File Offset: 0x000059F4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HumanLimit>.NativeClassPtr, ref this));
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00007808 File Offset: 0x00005A08
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00007823 File Offset: 0x00005A23
		public bool useDefaultValues
		{
			get
			{
				return this.m_UseDefaultValues != 0;
			}
			set
			{
				this.m_UseDefaultValues = (value ? 1 : 0);
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00007834 File Offset: 0x00005A34
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0000784C File Offset: 0x00005A4C
		public Vector3 min
		{
			get
			{
				return this.m_Min;
			}
			set
			{
				this.m_Min = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00007858 File Offset: 0x00005A58
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00007870 File Offset: 0x00005A70
		public Vector3 max
		{
			get
			{
				return this.m_Max;
			}
			set
			{
				this.m_Max = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0000787C File Offset: 0x00005A7C
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00007894 File Offset: 0x00005A94
		public Vector3 center
		{
			get
			{
				return this.m_Center;
			}
			set
			{
				this.m_Center = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000393 RID: 915 RVA: 0x000078A0 File Offset: 0x00005AA0
		// (set) Token: 0x06000394 RID: 916 RVA: 0x000078B8 File Offset: 0x00005AB8
		public float axisLength
		{
			get
			{
				return this.m_AxisLength;
			}
			set
			{
				this.m_AxisLength = value;
			}
		}

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeFieldInfoPtr_m_Min;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeFieldInfoPtr_m_Max;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeFieldInfoPtr_m_Center;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeFieldInfoPtr_m_AxisLength;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeFieldInfoPtr_m_UseDefaultValues;

		// Token: 0x0400013F RID: 319
		[FieldOffset(0)]
		public Vector3 m_Min;

		// Token: 0x04000140 RID: 320
		[FieldOffset(12)]
		public Vector3 m_Max;

		// Token: 0x04000141 RID: 321
		[FieldOffset(24)]
		public Vector3 m_Center;

		// Token: 0x04000142 RID: 322
		[FieldOffset(36)]
		public float m_AxisLength;

		// Token: 0x04000143 RID: 323
		[FieldOffset(40)]
		public int m_UseDefaultValues;
	}
}
