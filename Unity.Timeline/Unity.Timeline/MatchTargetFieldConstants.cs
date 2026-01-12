using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x0200000B RID: 11
	public static class MatchTargetFieldConstants : Object
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00003CB4 File Offset: 0x00001EB4
		// Note: this type is marked as 'beforefieldinit'.
		static MatchTargetFieldConstants()
		{
			Il2CppClassPointerStore<MatchTargetFieldConstants>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "MatchTargetFieldConstants");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MatchTargetFieldConstants>.NativeClassPtr);
			MatchTargetFieldConstants.NativeFieldInfoPtr_All = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchTargetFieldConstants>.NativeClassPtr, "All");
			MatchTargetFieldConstants.NativeFieldInfoPtr_None = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchTargetFieldConstants>.NativeClassPtr, "None");
			MatchTargetFieldConstants.NativeFieldInfoPtr_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchTargetFieldConstants>.NativeClassPtr, "Position");
			MatchTargetFieldConstants.NativeFieldInfoPtr_Rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchTargetFieldConstants>.NativeClassPtr, "Rotation");
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000225C File Offset: 0x0000045C
		public MatchTargetFieldConstants(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003D34 File Offset: 0x00001F34
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003D52 File Offset: 0x00001F52
		public unsafe static MatchTargetFields All
		{
			get
			{
				MatchTargetFields matchTargetFields;
				IL2CPP.il2cpp_field_static_get_value(MatchTargetFieldConstants.NativeFieldInfoPtr_All, (void*)(&matchTargetFields));
				return matchTargetFields;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MatchTargetFieldConstants.NativeFieldInfoPtr_All, (void*)(&value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003D64 File Offset: 0x00001F64
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003D82 File Offset: 0x00001F82
		public unsafe static MatchTargetFields None
		{
			get
			{
				MatchTargetFields matchTargetFields;
				IL2CPP.il2cpp_field_static_get_value(MatchTargetFieldConstants.NativeFieldInfoPtr_None, (void*)(&matchTargetFields));
				return matchTargetFields;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MatchTargetFieldConstants.NativeFieldInfoPtr_None, (void*)(&value));
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003D94 File Offset: 0x00001F94
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003DB2 File Offset: 0x00001FB2
		public unsafe static MatchTargetFields Position
		{
			get
			{
				MatchTargetFields matchTargetFields;
				IL2CPP.il2cpp_field_static_get_value(MatchTargetFieldConstants.NativeFieldInfoPtr_Position, (void*)(&matchTargetFields));
				return matchTargetFields;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MatchTargetFieldConstants.NativeFieldInfoPtr_Position, (void*)(&value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003DC4 File Offset: 0x00001FC4
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00003DE2 File Offset: 0x00001FE2
		public unsafe static MatchTargetFields Rotation
		{
			get
			{
				MatchTargetFields matchTargetFields;
				IL2CPP.il2cpp_field_static_get_value(MatchTargetFieldConstants.NativeFieldInfoPtr_Rotation, (void*)(&matchTargetFields));
				return matchTargetFields;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MatchTargetFieldConstants.NativeFieldInfoPtr_Rotation, (void*)(&value));
			}
		}

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_All;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_None;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_Position;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_Rotation;
	}
}
