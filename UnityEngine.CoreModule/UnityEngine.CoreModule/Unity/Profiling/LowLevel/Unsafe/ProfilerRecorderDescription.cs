using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Profiling.LowLevel.Unsafe
{
	// Token: 0x0200001D RID: 29
	[StructLayout(2)]
	public struct ProfilerRecorderDescription
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000039FC File Offset: 0x00001BFC
		public unsafe MarkerFlags Flags
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilerRecorderDescription.NativeMethodInfoPtr_get_Flags_Public_get_MarkerFlags_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003A40 File Offset: 0x00001C40
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilerRecorderDescription()
		{
			Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Profiling.LowLevel.Unsafe", "ProfilerRecorderDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr);
			ProfilerRecorderDescription.NativeFieldInfoPtr_category = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, "category");
			ProfilerRecorderDescription.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, "flags");
			ProfilerRecorderDescription.NativeFieldInfoPtr_dataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, "dataType");
			ProfilerRecorderDescription.NativeFieldInfoPtr_unitType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, "unitType");
			ProfilerRecorderDescription.NativeFieldInfoPtr_reserved0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, "reserved0");
			ProfilerRecorderDescription.NativeFieldInfoPtr_nameUtf8Len = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, "nameUtf8Len");
			ProfilerRecorderDescription.NativeFieldInfoPtr_nameUtf8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, "nameUtf8");
			ProfilerRecorderDescription.NativeMethodInfoPtr_get_Flags_Public_get_MarkerFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, 100663340);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003B10 File Offset: 0x00001D10
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProfilerRecorderDescription>.NativeClassPtr, ref this));
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003B22 File Offset: 0x00001D22
		public ProfilerCategory Category
		{
			get
			{
				return this.category;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00003B2A File Offset: 0x00001D2A
		public ProfilerMarkerDataType DataType
		{
			get
			{
				return this.dataType;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003B32 File Offset: 0x00001D32
		public ProfilerMarkerDataUnit UnitType
		{
			get
			{
				return this.unitType;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00003B3A File Offset: 0x00001D3A
		public int NameUtf8Len
		{
			get
			{
				return this.nameUtf8Len;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003B42 File Offset: 0x00001D42
		public unsafe byte* NameUtf8
		{
			get
			{
				return this.nameUtf8;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00003B4A File Offset: 0x00001D4A
		public string Name
		{
			get
			{
				return ProfilerUnsafeUtility.Utf8ToString(this.nameUtf8, this.nameUtf8Len);
			}
		}

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_category;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_dataType;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_unitType;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_reserved0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_nameUtf8Len;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_nameUtf8;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Public_get_MarkerFlags_0;

		// Token: 0x0400007F RID: 127
		[FieldOffset(0)]
		public readonly ProfilerCategory category;

		// Token: 0x04000080 RID: 128
		[FieldOffset(2)]
		public readonly MarkerFlags flags;

		// Token: 0x04000081 RID: 129
		[FieldOffset(4)]
		public readonly ProfilerMarkerDataType dataType;

		// Token: 0x04000082 RID: 130
		[FieldOffset(5)]
		public readonly ProfilerMarkerDataUnit unitType;

		// Token: 0x04000083 RID: 131
		[FieldOffset(8)]
		public readonly int reserved0;

		// Token: 0x04000084 RID: 132
		[FieldOffset(12)]
		public readonly int nameUtf8Len;

		// Token: 0x04000085 RID: 133
		[FieldOffset(16)]
		public readonly IntPtr nameUtf8;
	}
}
